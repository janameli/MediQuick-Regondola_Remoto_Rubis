using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediQuick.Data;
using MediQuick.Filters;
using MediQuick.Models;

namespace MediQuick.Controllers
{
    // Patient-facing emergency report controller
    [Route("Reports")]
    public class ReportsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(AppDbContext db, ILogger<ReportsController> logger)
        { _db = db; _logger = logger; }

        // ── GET /Reports/Submit ────────────────────────────────────────────
        [HttpGet("Submit")]
        [AuthorizeRole("Patient")]
        public IActionResult Submit() => View("~/Views/Reports/Submit.cshtml", new EmergencyReport());

        // ── POST /Reports/Submit ───────────────────────────────────────────
        [HttpPost("Submit")]
        [AuthorizeRole("Patient")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(EmergencyReport model)
        {
            // Only validate the fields the patient fills in
            ModelState.Remove("UserId");
            ModelState.Remove("Status");
            ModelState.Remove("ReportedAt");
            ModelState.Remove("User");

            if (!ModelState.IsValid)
                return View("~/Views/Reports/Submit.cshtml", model);

            try
            {
                var userId = SessionHelper.GetUserId(HttpContext.Session);
                if (!userId.HasValue)
                {
                    TempData["Error"] = "Session expired. Please log in again.";
                    return RedirectToAction("Login", "Account");
                }

                model.UserId     = userId.Value;
                model.Status     = "Pending";
                model.ReportedAt = DateTime.UtcNow;

                _db.EmergencyReports.Add(model);
                await _db.SaveChangesAsync();

                // Audit log
                _db.AuditLogs.Add(new AuditLog
                {
                    UserId    = userId.Value,
                    Action    = "Created",
                    Entity    = "EmergencyReport",
                    EntityId  = model.Id,
                    Timestamp = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();

                TempData["Success"] = $"Emergency report #{model.Id} submitted successfully. Stay safe.";
                return RedirectToAction("Confirmation", new { id = model.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Submit emergency report failed for user {UserId}",
                    SessionHelper.GetUserId(HttpContext.Session));
                TempData["Error"] = "Could not submit your report. Please try again.";
                return View("~/Views/Reports/Submit.cshtml", model);
            }
        }

        // ── GET /Reports/Confirmation/5 ────────────────────────────────────
        [HttpGet("Confirmation/{id:int}")]
        [AuthorizeRole("Patient")]
        public async Task<IActionResult> Confirmation(int id)
        {
            var userId = SessionHelper.GetUserId(HttpContext.Session);
            var report = await _db.EmergencyReports
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (report == null)
            {
                TempData["Error"] = "Report not found.";
                return RedirectToAction("MyReports");
            }
            return View("~/Views/Reports/Confirmation.cshtml", report);
        }

        // ── GET /Reports/MyReports ─────────────────────────────────────────
        [HttpGet("MyReports")]
        [AuthorizeRole("Patient")]
        public async Task<IActionResult> MyReports()
        {
            var userId  = SessionHelper.GetUserId(HttpContext.Session);
            var reports = await _db.EmergencyReports
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.ReportedAt)
                .ToListAsync();
            return View("~/Views/Reports/MyReports.cshtml", reports);
        }
    }
}
