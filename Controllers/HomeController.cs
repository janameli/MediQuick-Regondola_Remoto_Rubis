using Microsoft.AspNetCore.Mvc;
using MediQuick.Filters;

namespace MediQuick.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult About() => View();

        // Custom 404 page — triggered by UseStatusCodePagesWithReExecute
        public IActionResult NotFound(int? code)
        {
            Response.StatusCode = code ?? 404;
            ViewData["Title"] = code == 404 ? "Page Not Found" : $"Error {code}";
            return View("NotFound");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}
