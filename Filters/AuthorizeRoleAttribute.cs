using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MediQuick.Filters
{
    /// <summary>
    /// Custom authorization filter. Replaces ASP.NET Identity.
    /// Usage:
    ///   [AuthorizeRole]                          — any authenticated user
    ///   [AuthorizeRole("Admin")]                 — Admin only
    ///   [AuthorizeRole("Admin", "HealthWorker")] — Admin or HealthWorker
    ///   [AuthorizeRole("Patient")]               — Patient only
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class AuthorizeRoleAttribute : ActionFilterAttribute
    {
        private readonly string[] _roles;

        public AuthorizeRoleAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var userId  = session.GetInt32("UserId");
            var role    = session.GetString("UserRole");

            // Not logged in at all
            if (userId == null || string.IsNullOrEmpty(role))
            {
                SetTempData(context, "Error", "Please log in to access that page.");
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            // Logged in but wrong role (only checked when roles are specified)
            if (_roles.Length > 0 && !_roles.Contains(role))
            {
                SetTempData(context, "Error", "You do not have permission to access that page.");
                context.Result = new RedirectToActionResult("Index", "Home", null);
                return;
            }

            base.OnActionExecuting(context);
        }

        private static void SetTempData(ActionExecutingContext context, string key, string value)
        {
            var factory = context.HttpContext.RequestServices
                .GetRequiredService<Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataDictionaryFactory>();
            factory.GetTempData(context.HttpContext)[key] = value;
        }
    }
}
