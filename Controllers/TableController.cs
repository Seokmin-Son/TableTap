using Microsoft.AspNetCore.Mvc;
using TableTap.Models;

namespace TableTap.Controllers
{
    public class TableController : Controller
    {
        public static List<DiningTable> GetTables()
        {
            return new List<DiningTable>
            {
                new DiningTable
                {
                    Id = 1,
                    TableNumber = 1,
                    Capacity = 2,
                    IsAvailable = true
                },

                new DiningTable
                {
                    Id = 2,
                    TableNumber = 2,
                    Capacity = 2,
                    IsAvailable = true
                },

                new DiningTable
                {
                    Id = 3,
                    TableNumber = 3,
                    Capacity = 4,
                    IsAvailable = false
                },

                new DiningTable
                {
                    Id = 4,
                    TableNumber = 4,
                    Capacity = 4,
                    IsAvailable = true
                },

                new DiningTable
                {
                    Id = 5,
                    TableNumber = 5,
                    Capacity = 6,
                    IsAvailable = true
                },

                new DiningTable
                {
                    Id = 6,
                    TableNumber = 6,
                    Capacity = 6,
                    IsAvailable = true
                }
            };
        }

        // Customers cannot choose a table; send them to the admin setup page.
        public IActionResult Index()
        {
            return RedirectToAction("Setup");
        }

        // Admin: assign this tablet to a table and reset it
        public IActionResult Setup()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.TableNumber = HttpContext.Session.GetInt32("TableNumber");

            return View(GetTables());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Select(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            var table = GetTables()
                .FirstOrDefault(x => x.Id == id && x.IsAvailable);

            if (table == null)
            {
                return BadRequest("Table is not available.");
            }

            HttpContext.Session.SetInt32("TableId", table.Id);

            HttpContext.Session.SetInt32(
                "TableNumber", table.TableNumber);

            TempData["Message"] = $"This tablet is now Table {table.TableNumber}.";

            return RedirectToAction("Setup");
        }

        // End the current visit: clear this tablet's cart and orders.
        // Orders already saved in Firebase stay in Order Records.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reset()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            HttpContext.Session.Remove("Cart");
            HttpContext.Session.Remove("CurrentOrder");
            HttpContext.Session.Remove("OrderHistory");
            HttpContext.Session.Remove("PaymentMethod");

            TempData["Message"] = "Table reset. Ready for new customers.";

            return RedirectToAction("Setup");
        }
    }
}
