using Microsoft.AspNetCore.Mvc;
using TableTap.Models;

namespace TableTap.Controllers
{
    public class MenuController : Controller
    {
        // Display customer menu
        public IActionResult Index()
        {
            return View();
        }

        // Admin: menu list
        public IActionResult Manage()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        public IActionResult Create()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            return View(new MenuItem());
        }

        public IActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            return View(new MenuItem { Id = id });
        }

        public IActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            return View(new MenuItem { Id = id });
        }
    }
}
