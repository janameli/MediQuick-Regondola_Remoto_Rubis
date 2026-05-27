using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediQuick.Data;
using MediQuick.Filters;
using MediQuick.Models;

namespace MediQuick.Controllers.Admin
{
    [AuthorizeRole("Admin", "HealthWorker")]
    [Route("Admin/Appointments")]
    public class AppointmentsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<AppointmentsController> _logger;
        public AppointmentsController(AppDbContext db, ILogger<AppointmentsController> logger) { _db = db; _logger = logger; }

        [HttpGet(""), HttpGet("Index")]
        public async Task<IActionResult> Index(string? status, int? clinicId, string? from, string? to, int page = 1)
        {
            ViewData["Title"] = "Appointment Requests";
            const int pageSize = 10;
            var q = _db.AppointmentRequests.Include(a => a.User).Include(a => a.Clinic).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status) && status != "All") q = q.Where(a => a.Status == status);
            if (clinicId.HasValue) q = q.Where(a => a.ClinicId == clinicId);
            if (DateTime.TryParse(from, out var fd)) q = q.Where(a => a.RequestedDate >= fd);
            if (DateTime.TryParse(to,   out var td)) q = q.Where(a => a.RequestedDate <= td);
            var total = await q.CountAsync();
            var items = await q.OrderByDescending(a => a.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewBag.Status     = status; ViewBag.ClinicId = clinicId; ViewBag.From = from; ViewBag.To = to;
            ViewBag.Page       = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.TotalCount = total;
            ViewBag.Clinics    = await _db.Clinics.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
            return View("~/Views/Admin/Appointments/Index.cshtml", items);
        }

        [HttpPost("Confirm/{id:int}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            try
            {
                var appt = await _db.AppointmentRequests.FindAsync(id);
                if (appt == null) { TempData["Error"] = "Appointment not found."; return RedirectToAction("Index"); }
                var old = appt.Status;
                appt.Status = "Confirmed";
                await _db.SaveChangesAsync();
                var uid = SessionHelper.GetUserId(HttpContext.Session) ?? 0;
                _db.AuditLogs.Add(new AuditLog { UserId = uid, Action = $"StatusChanged:{old}→Confirmed", Entity = "AppointmentRequest", EntityId = id, Timestamp = DateTime.UtcNow });
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Appointment #{id} confirmed successfully.";
            }
            catch (Exception ex) { _logger.LogError(ex, "Confirm appt {id}", id); TempData["Error"] = "Could not confirm appointment."; }
            return RedirectToAction("Index");
        }

        [HttpPost("Cancel/{id:int}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                var appt = await _db.AppointmentRequests.FindAsync(id);
                if (appt == null) { TempData["Error"] = "Appointment not found."; return RedirectToAction("Index"); }
                var old = appt.Status;
                appt.Status = "Cancelled";
                await _db.SaveChangesAsync();
                var uid = SessionHelper.GetUserId(HttpContext.Session) ?? 0;
                _db.AuditLogs.Add(new AuditLog { UserId = uid, Action = $"StatusChanged:{old}→Cancelled", Entity = "AppointmentRequest", EntityId = id, Timestamp = DateTime.UtcNow });
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Appointment #{id} cancelled.";
            }
            catch (Exception ex) { _logger.LogError(ex, "Cancel appt {id}", id); TempData["Error"] = "Could not cancel appointment."; }
            return RedirectToAction("Index");
        }
    }
}
