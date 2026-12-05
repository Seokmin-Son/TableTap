using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using TableTap.Models;
using System.Text.Json;

namespace TableTap.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Cart");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PlaceOrder()
        {
            var tableId = HttpContext.Session.GetInt32("TableId");
            var tableNumber = HttpContext.Session.GetInt32("TableNumber");
            var cartData = HttpContext.Session.GetString("Cart");

            if (!tableId.HasValue || !tableNumber.HasValue)
            {
                return RedirectToAction("Index", "Table");
            }

            var table = TableController.GetTables()
                .FirstOrDefault(x => x.Id == tableId.Value
                                  && x.IsAvailable);

            if (table == null)
            {
                return RedirectToAction("Index", "Table");
            }

            if (string.IsNullOrEmpty(cartData))
            {
                return RedirectToAction("Index", "Cart");
            }

            var cart = JsonSerializer.Deserialize<List<CartItem>>(cartData);

            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            var order = new Order
            {
                Id = Guid.NewGuid().ToString(),
                TableId = table.Id,
                TableNumber = table.TableNumber,
                Items = cart,
                TotalAmount = cart.Sum(x => x.TotalPrice),
                OrderDate = DateTime.Now,
                Status = "Pending",
                PaymentStatus = "Unpaid"
            };

            HttpContext.Session.SetString(
                "CurrentOrder",
                JsonSerializer.Serialize(order));

            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Confirmation");
        }

        public IActionResult Confirmation()
        {
            var orderData = HttpContext.Session
                .GetString("CurrentOrder");

            if (string.IsNullOrEmpty(orderData))
            {
                return RedirectToAction("Index", "Menu");
            }

            var order = JsonSerializer
                .Deserialize<Order>(orderData);

            if (order == null)
            {
                return RedirectToAction("Index", "Menu");
            }

            return View(order);
        }
    }
}
