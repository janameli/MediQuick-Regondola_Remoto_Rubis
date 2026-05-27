using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediQuick.Data;
using MediQuick.Filters;
using MediQuick.Models;

namespace MediQuick.Controllers.Admin
{
    [AuthorizeRole("Admin", "HealthWorker")]
    [Route("Admin/Clinics")]
    public class ClinicsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<ClinicsController> _logger;
        public ClinicsController(AppDbContext db, ILogger<ClinicsController> logger) { _db = db; _logger = logger; }

        [HttpGet(""), HttpGet("Index")]
        public async Task<IActionResult> Index(string? search, string? barangay)
        {
            ViewData["Title"] = "Clinics";
            var q = _db.Clinics.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))   q = q.Where(c => c.Name.Contains(search) || c.Address.Contains(search));
            if (!string.IsNullOrWhiteSpace(barangay)) q = q.Where(c => c.Barangay == barangay);
            var items = await q.OrderBy(c => c.Barangay).ThenBy(c => c.Name).ToListAsync();
            ViewBag.Search    = search;
            ViewBag.Barangay  = barangay;
            ViewBag.Barangays = await _db.Clinics.Select(c => c.Barangay).Distinct().OrderBy(b => b).ToListAsync();
            return View("~/Views/Admin/Clinics/Index.cshtml", items);
        }

        [HttpGet("Create")]
        public IActionResult Create()
        {
            ViewData["Title"]  = "Add Clinic";
            ViewBag.Barangays  = PolanguiBarangays();
            return View("~/Views/Admin/Clinics/Form.cshtml", new Clinic());
        }

        [HttpPost("Create"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Clinic model)
        {
            ViewBag.Barangays = PolanguiBarangays();
            if (!ModelState.IsValid) { ViewData["Title"] = "Add Clinic"; return View("~/Views/Admin/Clinics/Form.cshtml", model); }
            try
            {
                model.IsActive = true;
                _db.Clinics.Add(model);
                await _db.SaveChangesAsync();
                await LogAsync("Created", "Clinic", model.Id);
                TempData["Success"] = $"Clinic \"{model.Name}\" added successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex) { _logger.LogError(ex, "Create clinic failed"); TempData["Error"] = "Could not add clinic."; return View("~/Views/Admin/Clinics/Form.cshtml", model); }
        }

        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var clinic = await _db.Clinics.FindAsync(id);
            if (clinic == null) { TempData["Error"] = "Clinic not found."; return RedirectToAction("Index"); }
            ViewData["Title"]  = "Edit Clinic";
            ViewBag.Barangays  = PolanguiBarangays();
            return View("~/Views/Admin/Clinics/Form.cshtml", clinic);
        }

        [HttpPost("Edit/{id:int}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Clinic model)
        {
            ViewBag.Barangays = PolanguiBarangays();
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) { ViewData["Title"] = "Edit Clinic"; return View("~/Views/Admin/Clinics/Form.cshtml", model); }
            try
            {
                var ex = await _db.Clinics.FindAsync(id);
                if (ex == null) { TempData["Error"] = "Clinic not found."; return RedirectToAction("Index"); }
                ex.Name = model.Name; ex.Address = model.Address; ex.Barangay = model.Barangay;
                ex.ContactNumber = model.ContactNumber; ex.Latitude = model.Latitude;
                ex.Longitude = model.Longitude; ex.OperatingHours = model.OperatingHours;
                await _db.SaveChangesAsync();
                await LogAsync("Updated", "Clinic", id);
                TempData["Success"] = $"Clinic \"{ex.Name}\" updated.";
                return RedirectToAction("Index");
            }
            catch (Exception e) { _logger.LogError(e, "Edit clinic {id} failed", id); TempData["Error"] = "Could not update clinic."; return View("~/Views/Admin/Clinics/Form.cshtml", model); }
        }

        [HttpPost("Delete/{id:int}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var clinic = await _db.Clinics.FindAsync(id);
                if (clinic == null) { TempData["Error"] = "Clinic not found."; return RedirectToAction("Index"); }
                clinic.IsActive = false;
                await _db.SaveChangesAsync();
                await LogAsync("Deleted", "Clinic", id);
                TempData["Success"] = $"Clinic \"{clinic.Name}\" deactivated.";
            }
            catch (Exception ex) { _logger.LogError(ex, "Delete clinic {id}", id); TempData["Error"] = "Could not deactivate clinic."; }
            return RedirectToAction("Index");
        }

        private async Task LogAsync(string action, string entity, int entityId)
        {
            try { var uid = SessionHelper.GetUserId(HttpContext.Session) ?? 0; _db.AuditLogs.Add(new AuditLog { UserId = uid, Action = action, Entity = entity, EntityId = entityId, Timestamp = DateTime.UtcNow }); await _db.SaveChangesAsync(); }
            catch (Exception ex) { _logger.LogWarning(ex, "Audit log failed"); }
        }

        private static List<string> PolanguiBarangays() => new() {
            "Agos","Alsam Ibaba","Alsam Ilaya","Alvarez","Anopol","Apad","Bacolod","Badian","Bagumbayan","Balaba",
            "Balangibang","Balinad","Balogo","Bantayan","Busac","Busai","Caibigan","Calabanga","Caraycayon",
            "Casusungan","Catanusan","Cobo","Cologcogan","Dap-dap","Duang Niog","Gumabao","Ikpan","Kinale",
            "Kinuartilan","La Medalla","Lanigay","Lidong","Lourdes","Mabini","Magpanambo","Magurang","Nagas",
            "Narra","Pag-Asa","Palale Ibaba","Palale Ilaya","Pandan","Paulba","Paulog","Pinamanaan","Poblacion",
            "Salvacion","San Antonio","San Francisco","San Isidro","San Jose","San Juan","San Miguel","San Pablo",
            "San Roque","San Vicente","Santa Cruz","Santa Elena","Santa Teresita","Santo Domingo","Sto. Cristo",
            "Sugcad","Tagas","Tambo Ibaba","Tambo Ilaya","Tawog","Tinago","Ubaliw"
        };
    }
}
