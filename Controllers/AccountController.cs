using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediQuick.Data;
using MediQuick.Filters;
using MediQuick.Models;
using MediQuick.ViewModels;

namespace MediQuick.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<AccountController> _logger;

        public AccountController(AppDbContext db, ILogger<AccountController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // GET /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (SessionHelper.IsLoggedIn(HttpContext.Session))
                return RedirectByRole();

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        // POST /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var user = await _db.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == model.Email.ToLower().Trim());

                if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
                {
                    ModelState.AddModelError(string.Empty, "Invalid email or password. Please try again.");
                    return View(model);
                }

                if (!user.IsActive)
                {
                    ModelState.AddModelError(string.Empty, "Your account has been deactivated. Please contact the administrator.");
                    return View(model);
                }

                SessionHelper.SetUser(HttpContext.Session, user);
                await LogAuditAsync(user.Id, "Login", "ApplicationUser", user.Id);

                TempData["Success"] = $"Welcome back, {user.FullName}!";

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectByRole();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for {Email}", model.Email);
                TempData["Error"] = "An unexpected error occurred. Please try again.";
                return View(model);
            }
        }

        // GET /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            if (SessionHelper.IsLoggedIn(HttpContext.Session))
                return RedirectByRole();

            ViewBag.Barangays = PolanguiBarangays();
            return View(new RegisterViewModel());
        }

        // POST /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            ViewBag.Barangays = PolanguiBarangays();

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var emailExists = await _db.Users
                    .AnyAsync(u => u.Email.ToLower() == model.Email.ToLower().Trim());

                if (emailExists)
                {
                    ModelState.AddModelError("Email", "An account with this email address already exists.");
                    return View(model);
                }

                var user = new ApplicationUser
                {
                    FullName = model.FullName.Trim(),
                    Email = model.Email.ToLower().Trim(),
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    Role = "Patient",
                    Barangay = model.Barangay?.Trim(),
                    ContactNumber = model.ContactNumber?.Trim(),
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _db.Users.Add(user);
                await _db.SaveChangesAsync();
                await LogAuditAsync(user.Id, "Created", "ApplicationUser", user.Id);

                TempData["Success"] = "Account created successfully! Please log in.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for {Email}", model.Email);
                TempData["Error"] = "An unexpected error occurred during registration. Please try again.";
                return View(model);
            }
        }

        // GET /Account/Logout
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            var userId = SessionHelper.GetUserId(HttpContext.Session);
            if (userId.HasValue)
                await LogAuditAsync(userId.Value, "Logout", "ApplicationUser", userId.Value);

            SessionHelper.ClearUser(HttpContext.Session);
            TempData["Success"] = "You have been logged out successfully.";
            return RedirectToAction("Login");
        }

        // GET /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied() => View();

        // Helpers
        private IActionResult RedirectByRole()
        {
            return SessionHelper.GetUserRole(HttpContext.Session) switch
            {
                "Admin" => RedirectToAction("Index", "Dashboard"),
                "HealthWorker" => RedirectToAction("Index", "Dashboard"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        private async Task LogAuditAsync(int userId, string action, string entity, int entityId)
        {
            try
            {
                _db.AuditLogs.Add(new AuditLog
                {
                    UserId = userId,
                    Action = action,
                    Entity = entity,
                    EntityId = entityId,
                    Timestamp = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Audit log failed: {Action} {Entity}:{EntityId}", action, entity, entityId);
            }
        }

        public static List<string> PolanguiBarangays() => new()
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
