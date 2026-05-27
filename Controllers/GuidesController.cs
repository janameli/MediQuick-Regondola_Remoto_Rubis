using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediQuick.Data;

namespace MediQuick.Controllers
{
    [Route("Guides")]
    public class GuidesController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<GuidesController> _logger;

        public GuidesController(AppDbContext db, ILogger<GuidesController> logger)
        { _db = db; _logger = logger; }

        // GET /Guides  or  /Guides?category=Burns&search=wound
        [HttpGet(""), HttpGet("Index")]
        public async Task<IActionResult> Index(string? category, string? search)
        {
            ViewData["Title"] = "First-Aid Guides";
            try
            {
                var query = _db.FirstAidGuides
                    .Where(g => g.IsActive)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(category) && category != "All")
                    query = query.Where(g => g.Category == category);

                if (!string.IsNullOrWhiteSpace(search))
                    query = query.Where(g =>
                        g.Title.Contains(search) ||
                        g.Steps.Contains(search));

                var guides = await query
                    .OrderBy(g => g.Category)
                    .ThenBy(g => g.Title)
                    .ToListAsync();

                ViewBag.Category = category ?? "All";
                ViewBag.Search   = search ?? "";
                ViewBag.Categories = new[] {
                    "Burns","Choking","Fractures","Bleeding",
                    "Drowning","Poisoning","Disaster","Fever"
                };

                return View("~/Views/Guides/Index.cshtml", guides);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading guides");
                TempData["Error"] = "Could not load guides. Please try again.";
                return View("~/Views/Guides/Index.cshtml",
                    new List<MediQuick.Models.FirstAidGuide>());
            }
        }

        // GET /Guides/Details/5
        [HttpGet("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var guide = await _db.FirstAidGuides
                    .FirstOrDefaultAsync(g => g.Id == id && g.IsActive);

                if (guide == null)
                {
                    TempData["Error"] = "Guide not found.";
                    return RedirectToAction("Index");
                }

                ViewData["Title"] = guide.Title;
                return View("~/Views/Guides/Details.cshtml", guide);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading guide {Id}", id);
                TempData["Error"] = "Could not load guide.";
                return RedirectToAction("Index");
            }
        }
    }
}
