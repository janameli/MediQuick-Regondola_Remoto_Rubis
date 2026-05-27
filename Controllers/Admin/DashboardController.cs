using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediQuick.Data;
using MediQuick.Filters;

namespace MediQuick.Controllers.Admin
{
    [AuthorizeRole("Admin", "HealthWorker")]
    [Route("Dashboard")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<DashboardController> _logger;
        public DashboardController(AppDbContext db, ILogger<DashboardController> logger)
        { _db = db; _logger = logger; }

        [HttpGet(""), HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Dashboard";
            ViewData["Layout"] = "~/Views/Shared/_AdminLayout.cshtml";
            try
            {
                ViewBag.TotalUsers      = await _db.Users.CountAsync();
                ViewBag.TotalGuides     = await _db.FirstAidGuides.CountAsync(g => g.IsActive);
                ViewBag.ActiveClinics   = await _db.Clinics.CountAsync(c => c.IsActive);
                ViewBag.PendingReports  = await _db.EmergencyReports.CountAsync(r => r.Status == "Pending");
                ViewBag.PendingAppts    = await _db.AppointmentRequests.CountAsync(a => a.Status == "Pending");
                ViewBag.TotalPatients   = await _db.Users.CountAsync(u => u.Role == "Patient");

                ViewBag.RecentReports = await _db.EmergencyReports
                    .Include(r => r.User)
                    .OrderByDescending(r => r.ReportedAt)
                    .Take(10)
                    .ToListAsync();

                ViewBag.RecentAppointments = await _db.AppointmentRequests
                    .Include(a => a.User)
                    .Include(a => a.Clinic)
                    .OrderByDescending(a => a.CreatedAt)
                    .Take(10)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dashboard load error");
                TempData["Error"] = "Could not load dashboard data. Please try again.";
            }
            return View("~/Views/Admin/Dashboard/Index.cshtml");
        }
    }
}
