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

        public IActionResult Index()
        {
            return View(GetTables());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Select(int id)
        {
            var table = GetTables()
                .FirstOrDefault(x => x.Id == id && x.IsAvailable);

            if (table == null)
            {
                return BadRequest("Table is not available.");
            }

            HttpContext.Session.SetInt32("TableId", table.Id);

            HttpContext.Session.SetInt32(
                "TableNumber", table.TableNumber);

            return RedirectToAction("Index", "Menu");
        }
    }
}