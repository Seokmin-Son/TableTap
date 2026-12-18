using Microsoft.AspNetCore.Mvc;
using TableTap.Models;

namespace TableTap.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            HttpContext.Session.SetString("AdminEmail", model.Email);

            return RedirectToAction("Index", "Admin");
        }

        public IActionResult Logout()
        {
            // Keep this tablet's table number; remove only the admin login.
            HttpContext.Session.Remove("AdminEmail");

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

    }
}
