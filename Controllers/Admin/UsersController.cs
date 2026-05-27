using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediQuick.Data;
using MediQuick.Filters;
using MediQuick.Models;

namespace MediQuick.Controllers.Admin
{
    [AuthorizeRole("Admin")]
    [Route("Admin/Users")]
    public class UsersController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<UsersController> _logger;
        public UsersController(AppDbContext db, ILogger<UsersController> logger) { _db = db; _logger = logger; }

        [HttpGet(""), HttpGet("Index")]
        public async Task<IActionResult> Index(string? search, string? role, int page = 1)
        {
            ViewData["Title"] = "User Management";
            const int pageSize = 15;
            var q = _db.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search)) q = q.Where(u => u.FullName.Contains(search) || u.Email.Contains(search));
            if (!string.IsNullOrWhiteSpace(role) && role != "All") q = q.Where(u => u.Role == role);
            var total = await q.CountAsync();
            var items = await q.OrderBy(u => u.Role).ThenBy(u => u.FullName).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewBag.Search     = search; ViewBag.Role = role;
            ViewBag.Page       = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.TotalCount = total;
            return View("~/Views/Admin/Users/Index.cshtml", items);
        }

        [HttpPost("ToggleActive/{id:int}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            try
            {
                var user = await _db.Users.FindAsync(id);
                if (user == null) { TempData["Error"] = "User not found."; return RedirectToAction("Index"); }
                var myId = SessionHelper.GetUserId(HttpContext.Session);
                if (myId == id) { TempData["Error"] = "You cannot deactivate your own account."; return RedirectToAction("Index"); }
                user.IsActive = !user.IsActive;
                await _db.SaveChangesAsync();
                var uid = myId ?? 0;
                _db.AuditLogs.Add(new AuditLog { UserId = uid, Action = user.IsActive ? "Activated" : "Deactivated", Entity = "ApplicationUser", EntityId = id, Timestamp = DateTime.UtcNow });
                await _db.SaveChangesAsync();
                TempData["Success"] = $"User \"{user.FullName}\" {(user.IsActive ? "activated" : "deactivated")}.";
            }
            catch (Exception ex) { _logger.LogError(ex, "ToggleActive user {id}", id); TempData["Error"] = "Could not update user status."; }
            return RedirectToAction("Index");
        }

        [HttpPost("ChangeRole/{id:int}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(int id, string newRole)
        {
            var allowed = new[] { "Admin", "HealthWorker", "Patient" };
            if (!allowed.Contains(newRole)) { TempData["Error"] = "Invalid role."; return RedirectToAction("Index"); }
            try
            {
                var user = await _db.Users.FindAsync(id);
                if (user == null) { TempData["Error"] = "User not found."; return RedirectToAction("Index"); }
                var myId = SessionHelper.GetUserId(HttpContext.Session);
                if (myId == id) { TempData["Error"] = "You cannot change your own role."; return RedirectToAction("Index"); }
                var old = user.Role;
                user.Role = newRole;
                await _db.SaveChangesAsync();
                var uid = myId ?? 0;
                _db.AuditLogs.Add(new AuditLog { UserId = uid, Action = $"RoleChanged:{old}→{newRole}", Entity = "ApplicationUser", EntityId = id, Timestamp = DateTime.UtcNow });
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Role for \"{user.FullName}\" changed to {newRole}.";
            }
            catch (Exception ex) { _logger.LogError(ex, "ChangeRole user {id}", id); TempData["Error"] = "Could not change role."; }
            return RedirectToAction("Index");
        }
    }
}
