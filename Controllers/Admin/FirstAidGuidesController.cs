using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediQuick.Data;
using MediQuick.Filters;
using MediQuick.Models;

namespace MediQuick.Controllers.Admin
{
    [AuthorizeRole("Admin", "HealthWorker")]
    [Route("Admin/FirstAidGuides")]
    public class FirstAidGuidesController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<FirstAidGuidesController> _logger;
        private readonly IWebHostEnvironment _env;
        private static readonly string[] Categories = { "Burns","Choking","Fractures","Bleeding","Drowning","Poisoning","Disaster","Fever" };

        public FirstAidGuidesController(AppDbContext db, ILogger<FirstAidGuidesController> logger, IWebHostEnvironment env)
        { _db = db; _logger = logger; _env = env; }

        // GET /Admin/FirstAidGuides
        [HttpGet(""), HttpGet("Index")]
        public async Task<IActionResult> Index(string? search, string? category, int page = 1)
        {
            ViewData["Title"] = "First-Aid Guides";
            const int pageSize = 10;
            var query = _db.FirstAidGuides.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))  query = query.Where(g => g.Title.Contains(search));
            if (!string.IsNullOrWhiteSpace(category)) query = query.Where(g => g.Category == category);
            var total = await query.CountAsync();
            var items = await query.OrderByDescending(g => g.LastUpdated).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewBag.Search     = search;
            ViewBag.Category   = category;
            ViewBag.Categories = Categories;
            ViewBag.Page       = page;
            ViewBag.PageSize   = pageSize;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.TotalCount = total;
            return View("~/Views/Admin/FirstAidGuides/Index.cshtml", items);
        }

        // GET /Admin/FirstAidGuides/Details/5
        [HttpGet("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var guide = await _db.FirstAidGuides.FindAsync(id);
            if (guide == null) { TempData["Error"] = "Guide not found."; return RedirectToAction("Index"); }
            ViewData["Title"] = guide.Title;
            return View("~/Views/Admin/FirstAidGuides/Details.cshtml", guide);
        }

        // GET /Admin/FirstAidGuides/Create
        [HttpGet("Create")]
        public IActionResult Create()
        {
            ViewData["Title"] = "Add First-Aid Guide";
            ViewBag.Categories = Categories;
            return View("~/Views/Admin/FirstAidGuides/Form.cshtml", new FirstAidGuide());
        }

        // POST /Admin/FirstAidGuides/Create
        [HttpPost("Create"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FirstAidGuide model, IFormFile? imageFile)
        {
            ViewBag.Categories = Categories;
            if (!ModelState.IsValid) { ViewData["Title"] = "Add First-Aid Guide"; return View("~/Views/Admin/FirstAidGuides/Form.cshtml", model); }
            try
            {
                model.ImageUrl    = await SaveImageAsync(imageFile);
                model.LastUpdated = DateTime.UtcNow;
                model.IsActive    = true;
                _db.FirstAidGuides.Add(model);
                await _db.SaveChangesAsync();
                await LogAsync("Created", "FirstAidGuide", model.Id);
                TempData["Success"] = $"Guide \"{model.Title}\" created successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex) { _logger.LogError(ex, "Create guide failed"); TempData["Error"] = "Could not create guide. Please try again."; return View("~/Views/Admin/FirstAidGuides/Form.cshtml", model); }
        }

        // GET /Admin/FirstAidGuides/Edit/5
        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var guide = await _db.FirstAidGuides.FindAsync(id);
            if (guide == null) { TempData["Error"] = "Guide not found."; return RedirectToAction("Index"); }
            ViewData["Title"]  = "Edit Guide";
            ViewBag.Categories = Categories;
            return View("~/Views/Admin/FirstAidGuides/Form.cshtml", guide);
        }

        // POST /Admin/FirstAidGuides/Edit/5
        [HttpPost("Edit/{id:int}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FirstAidGuide model, IFormFile? imageFile)
        {
            ViewBag.Categories = Categories;
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) { ViewData["Title"] = "Edit Guide"; return View("~/Views/Admin/FirstAidGuides/Form.cshtml", model); }
            try
            {
                var existing = await _db.FirstAidGuides.FindAsync(id);
                if (existing == null) { TempData["Error"] = "Guide not found."; return RedirectToAction("Index"); }
                existing.Title       = model.Title;
                existing.Category    = model.Category;
                existing.Steps       = model.Steps;
                existing.LastUpdated = DateTime.UtcNow;
                if (imageFile != null) existing.ImageUrl = await SaveImageAsync(imageFile);
                await _db.SaveChangesAsync();
                await LogAsync("Updated", "FirstAidGuide", id);
                TempData["Success"] = $"Guide \"{existing.Title}\" updated successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex) { _logger.LogError(ex, "Edit guide {id} failed", id); TempData["Error"] = "Could not update guide. Please try again."; return View("~/Views/Admin/FirstAidGuides/Form.cshtml", model); }
        }

        // POST /Admin/FirstAidGuides/Delete/5
        [HttpPost("Delete/{id:int}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var guide = await _db.FirstAidGuides.FindAsync(id);
                if (guide == null) { TempData["Error"] = "Guide not found."; return RedirectToAction("Index"); }
                guide.IsActive = false;
                await _db.SaveChangesAsync();
                await LogAsync("Deleted", "FirstAidGuide", id);
                TempData["Success"] = $"Guide \"{guide.Title}\" has been deactivated.";
            }
            catch (Exception ex) { _logger.LogError(ex, "Delete guide {id} failed", id); TempData["Error"] = "Could not deactivate guide."; }
            return RedirectToAction("Index");
        }

        // POST /Admin/FirstAidGuides/Restore/5
        [HttpPost("Restore/{id:int}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            try
            {
                var guide = await _db.FirstAidGuides.FindAsync(id);
                if (guide == null) { TempData["Error"] = "Guide not found."; return RedirectToAction("Index"); }
                guide.IsActive = true;
                await _db.SaveChangesAsync();
                await LogAsync("Restored", "FirstAidGuide", id);
                TempData["Success"] = $"Guide \"{guide.Title}\" has been restored.";
            }
            catch (Exception ex) { _logger.LogError(ex, "Restore guide {id} failed", id); TempData["Error"] = "Could not restore guide."; }
            return RedirectToAction("Index");
        }

        private async Task<string?> SaveImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;
            var uploads = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploads);
            var ext  = Path.GetExtension(file.FileName).ToLower();
            var name = $"{Guid.NewGuid()}{ext}";
            await using var fs = new FileStream(Path.Combine(uploads, name), FileMode.Create);
            await file.CopyToAsync(fs);
            return $"/uploads/{name}";
        }

        private async Task LogAsync(string action, string entity, int entityId)
        {
            try
            {
                var userId = SessionHelper.GetUserId(HttpContext.Session) ?? 0;
                _db.AuditLogs.Add(new AuditLog { UserId = userId, Action = action, Entity = entity, EntityId = entityId, Timestamp = DateTime.UtcNow });
                await _db.SaveChangesAsync();
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Audit log failed"); }
        }
    }
}
