using Microsoft.AspNetCore.Mvc;

namespace TableTap.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            string? adminEmail =
                HttpContext.Session.GetString("AdminEmail");

            if (string.IsNullOrEmpty(adminEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
    }
}
