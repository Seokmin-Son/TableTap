using Microsoft.AspNetCore.Mvc;
using TableTap.Models;
using System.Text.Json;

namespace TableTap.Controllers
{
    public class CartController : Controller
    {
        private List<CartItem> GetCart()
        {
            var cart = HttpContext.Session.GetString("Cart");

            if (cart == null)
            {
                return new List<CartItem>();
            }

            return JsonSerializer.Deserialize<List<CartItem>>(cart)
                   ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(
                "Cart", JsonSerializer.Serialize(cart));
        }

        // Display shopping cart
        public IActionResult Index()
        {
            return View("~/Views/Menu/_Cart.cshtml", GetCart());
        }

        // Add food item to cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int id)
        {
            var menuItem = MenuController.GetMenuItems()
                .FirstOrDefault(x => x.Id == id && x.IsAvailable);

            if (menuItem == null)
            {
                return NotFound();
            }

            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(
                x => x.MenuItemId == id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    MenuItemId = menuItem.Id,
                    Name = menuItem.Name,
                    Price = menuItem.Price,
                    Quantity = 1
                });
            }

            SaveCart(cart);

            return RedirectToAction("Index", "Menu");
        }

        // Remove food item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(
                x => x.MenuItemId == id);

            if (item != null)
            {
                cart.Remove(item);
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        // Clear all items
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Index");
        }
    }
}