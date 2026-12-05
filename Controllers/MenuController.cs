using Microsoft.AspNetCore.Mvc;
using TableTap.Models;

namespace TableTap.Controllers
{
    public class MenuController : Controller
    {
        public static List<MenuItem> GetMenuItems()
        {
            var menuItems = new List<MenuItem>
            {
                new MenuItem
                {
                    Id = 1,
                    Name = "Chicken Burger",
                    Description = "Chicken burger with cheese and lettuce",
                    Price = 12.99m,
                    Category = "Burgers"
                },

                new MenuItem
                {
                    Id = 2,
                    Name = "Cheese Pizza",
                    Description = "Pizza with mozzarella cheese",
                    Price = 15.99m,
                    Category = "Pizza"
                },

                new MenuItem
                {
                    Id = 3,
                    Name = "French Fries",
                    Description = "Crispy golden fries",
                    Price = 5.99m,
                    Category = "Sides"
                },

                new MenuItem
                {
                    Id = 4,
                    Name = "Coca-Cola",
                    Description = "Cold soft drink",
                    Price = 2.99m,
                    Category = "Drinks"
                }
            };

            return menuItems;
        }

        // Display customer menu
        public IActionResult Index()
        {
            return View(GetMenuItems());
        }
    }
}