using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediQuick.Data;
using MediQuick.Filters;
using MediQuick.Models;
using MediQuick.ViewModels;

namespace MediQuick.Controllers
{
    // Patient-facing appointment controller
    [Route("Appointments")]
    public class AppointmentsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<AppointmentsController> _logger;

        public AppointmentsController(AppDbContext db, ILogger<AppointmentsController> logger)
        { _db = db; _logger = logger; }

        // ── GET /Appointments/Book ─────────────────────────────────────────
        [HttpGet("Book")]
        [AuthorizeRole("Patient")]
        public async Task<IActionResult> Book()
        {
            ViewBag.Clinics = await _db.Clinics
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
            return View("~/Views/Appointments/Book.cshtml", new AppointmentRequest());
        }

        // ── POST /Appointments/Book ────────────────────────────────────────
        [HttpPost("Book")]
        [AuthorizeRole("Patient")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(AppointmentRequest model)
        {
            ModelState.Remove("UserId");
            ModelState.Remove("Status");
            ModelState.Remove("CreatedAt");
            ModelState.Remove("User");
            ModelState.Remove("Clinic");

            ViewBag.Clinics = await _db.Clinics
                .Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();

            if (!ModelState.IsValid)
                return View("~/Views/Appointments/Book.cshtml", model);

            // Validate: date must be today or future
            if (model.RequestedDate.Date < DateTime.Today)
            {
                ModelState.AddModelError("RequestedDate",
                    "Appointment date cannot be in the past. Please select today or a future date.");
                return View("~/Views/Appointments/Book.cshtml", model);
            }

            var userId = SessionHelper.GetUserId(HttpContext.Session);
            if (!userId.HasValue)
            {
                TempData["Error"] = "Session expired. Please log in again.";
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Check for duplicate: same user + same clinic + same date
                var duplicate = await _db.AppointmentRequests.AnyAsync(a =>
                    a.UserId         == userId.Value &&
                    a.ClinicId       == model.ClinicId &&
                    a.RequestedDate  == model.RequestedDate.Date &&
                    a.Status         != "Cancelled");

                if (duplicate)
                {
                    ModelState.AddModelError(string.Empty,
                        "You already have an appointment request at this clinic on that date. Please choose a different date or clinic.");
                    return View("~/Views/Appointments/Book.cshtml", model);
                }

                model.UserId        = userId.Value;
                model.Status        = "Pending";
                model.CreatedAt     = DateTime.UtcNow;
                model.RequestedDate = model.RequestedDate.Date;

                _db.AppointmentRequests.Add(model);
                await _db.SaveChangesAsync();

                // Audit log
                _db.AuditLogs.Add(new AuditLog
                {
                    UserId    = userId.Value,
                    Action    = "Created",
                    Entity    = "AppointmentRequest",
                    EntityId  = model.Id,
                    Timestamp = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();

                TempData["Success"] = $"Appointment #{model.Id} booked successfully! Status: Pending.";
                return RedirectToAction("Confirmation", new { id = model.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Book appointment failed for user {UserId}", userId);
                TempData["Error"] = "Could not book appointment. Please try again.";
                return View("~/Views/Appointments/Book.cshtml", model);
            }
        }

        // ── GET /Appointments/Confirmation/5 ──────────────────────────────
        [HttpGet("Confirmation/{id:int}")]
        [AuthorizeRole("Patient")]
        public async Task<IActionResult> Confirmation(int id)
        {
            var userId = SessionHelper.GetUserId(HttpContext.Session);
            var appt   = await _db.AppointmentRequests
                .Include(a => a.Clinic)
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (appt == null) { TempData["Error"] = "Appointment not found."; return RedirectToAction("MyAppointments"); }
            return View("~/Views/Appointments/Confirmation.cshtml", appt);
        }

        // ── GET /Appointments/MyAppointments ──────────────────────────────
        [HttpGet("MyAppointments")]
        [AuthorizeRole("Patient")]
        public async Task<IActionResult> MyAppointments()
        {
            var userId = SessionHelper.GetUserId(HttpContext.Session);
            var appts  = await _db.AppointmentRequests
                .Include(a => a.Clinic)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
            return View("~/Views/Appointments/MyAppointments.cshtml", appts);
        }

        // ── POST /Appointments/Cancel/5 ────────────────────────────────────
        [HttpPost("Cancel/{id:int}")]
        [AuthorizeRole("Patient")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = SessionHelper.GetUserId(HttpContext.Session);
            try
            {
                var appt = await _db.AppointmentRequests
                    .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

                if (appt == null) { TempData["Error"] = "Appointment not found."; return RedirectToAction("MyAppointments"); }
                if (appt.Status != "Pending") { TempData["Error"] = "Only pending appointments can be cancelled."; return RedirectToAction("MyAppointments"); }

                var old = appt.Status;
                appt.Status = "Cancelled";
                await _db.SaveChangesAsync();

                _db.AuditLogs.Add(new AuditLog
                {
                    UserId    = userId ?? 0,
                    Action    = $"StatusChanged:{old}→Cancelled",
                    Entity    = "AppointmentRequest",
                    EntityId  = id,
                    Timestamp = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();

                TempData["Success"] = $"Appointment #{id} cancelled successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cancel appointment {id} failed", id);
                TempData["Error"] = "Could not cancel appointment. Please try again.";
            }
            return RedirectToAction("MyAppointments");
        }
    }
}
