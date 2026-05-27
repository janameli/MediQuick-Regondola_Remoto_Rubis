using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediQuick.Data;

namespace MediQuick.Controllers
{
    [Route("Clinics")]
    public class ClinicsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<ClinicsController> _logger;

        public ClinicsController(AppDbContext db, ILogger<ClinicsController> logger)
        { _db = db; _logger = logger; }

        // GET /Clinics
        [HttpGet(""), HttpGet("Index")]
        public async Task<IActionResult> Index(string? barangay)
        {
            ViewData["Title"] = "Find Clinics";
            try
            {
                var query = _db.Clinics
                    .Where(c => c.IsActive)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(barangay) && barangay != "All")
                    query = query.Where(c => c.Barangay == barangay);

                var clinics = await query
                    .OrderBy(c => c.Barangay)
                    .ThenBy(c => c.Name)
                    .ToListAsync();

                ViewBag.SelectedBarangay = barangay ?? "All";
                ViewBag.Barangays = PolanguiBarangays();

                return View("~/Views/Clinics/Index.cshtml", clinics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading clinics");
                TempData["Error"] = "Could not load clinics. Please try again.";
                return View("~/Views/Clinics/Index.cshtml",
                    new List<MediQuick.Models.Clinic>());
            }
        }
        private static List<string> PolanguiBarangays() => new()
        {
            "Agos", "Alnay", "Alomon", "Amoguis", "Anopol",
            "Apad", "Balaba", "Balangibang", "Balinad", "Basud",
            "Binagbangan (Pintor)", "Buyo", "Centro Occidental", "Centro Oriental", "Cepres",
            "Cotmon", "Cotnogan", "Danao", "Gabon", "Gamot",
            "Itaran", "Kinale", "Kinuartilan", "La Medalla", "La Purisima",
            "Lanigay", "Lidong", "Lourdes", "Magpanambo", "Magurang",
            "Matacon", "Maynaga", "Maysua", "Mendez", "Napo",
            "Pinagdapugan", "Ponso", "Salvacion", "San Roque", "Santa Cruz",
            "Santa Teresita", "Santicon", "Sugcad", "Ubaliw"
        };
    }
}