using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediQuick.Data;
using MediQuick.Filters;
using MediQuick.Models;

namespace MediQuick.Controllers.Admin
{
    [AuthorizeRole("Admin", "HealthWorker")]
    [Route("Admin/Reports")]
    public class ReportsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<ReportsController> _logger;
        public ReportsController(AppDbContext db, ILogger<ReportsController> logger) { _db = db; _logger = logger; }

        [HttpGet(""), HttpGet("Index")]
        public async Task<IActionResult> Index(string? status, string? from, string? to, int page = 1)
        {
            ViewData["Title"] = "Emergency Reports";
            const int pageSize = 10;
            var q = _db.EmergencyReports.Include(r => r.User).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status) && status != "All") q = q.Where(r => r.Status == status);
            if (DateTime.TryParse(from, out var fromDate)) q = q.Where(r => r.ReportedAt >= fromDate);
            if (DateTime.TryParse(to,   out var toDate))   q = q.Where(r => r.ReportedAt <= toDate.AddDays(1));
            var total = await q.CountAsync();
            var items = await q.OrderByDescending(r => r.ReportedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewBag.Status     = status; ViewBag.From = from; ViewBag.To = to;
            ViewBag.Page       = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.TotalCount = total;
            return View("~/Views/Admin/Reports/Index.cshtml", items);
        }

        [HttpGet("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var report = await _db.EmergencyReports.Include(r => r.User).FirstOrDefaultAsync(r => r.Id == id);
            if (report == null) { TempData["Error"] = "Report not found."; return RedirectToAction("Index"); }
            ViewData["Title"] = $"Report #{id}";
            return View("~/Views/Admin/Reports/Details.cshtml", report);
        }

        [HttpPost("UpdateStatus/{id:int}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string newStatus)
        {
            try
            {
                var report = await _db.EmergencyReports.FindAsync(id);
                if (report == null) { TempData["Error"] = "Report not found."; return RedirectToAction("Index"); }
                var oldStatus = report.Status;
                report.Status = newStatus;
                await _db.SaveChangesAsync();
                var uid = SessionHelper.GetUserId(HttpContext.Session) ?? 0;
                _db.AuditLogs.Add(new AuditLog { UserId = uid, Action = $"StatusChanged:{oldStatus}→{newStatus}", Entity = "EmergencyReport", EntityId = id, Timestamp = DateTime.UtcNow });
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Report #{id} marked as {newStatus}.";
            }
            catch (Exception ex) { _logger.LogError(ex, "UpdateStatus report {id}", id); TempData["Error"] = "Could not update status."; }
            return RedirectToAction("Details", new { id });
        }
    }
}
