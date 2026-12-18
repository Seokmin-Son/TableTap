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

        // Get previous orders
        private List<Order> GetOrderHistory()
        {
            var historyData = HttpContext.Session
                .GetString("OrderHistory");

            if (string.IsNullOrEmpty(historyData))
            {
                return new List<Order>();
            }

            return JsonSerializer
                .Deserialize<List<Order>>(historyData)
                ?? new List<Order>();
        }

        // Save order history
        private void SaveOrderHistory(List<Order> orders)
        {
            HttpContext.Session.SetString(
                "OrderHistory",
                JsonSerializer.Serialize(orders));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PlaceOrder()
        {
            var tableId = HttpContext.Session.GetInt32("TableId");

            var tableNumber = HttpContext.Session
                .GetInt32("TableNumber");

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

            var cart = JsonSerializer
                .Deserialize<List<CartItem>>(cartData);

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

            // Save current order
            HttpContext.Session.SetString(
                "CurrentOrder",
                JsonSerializer.Serialize(order));

            // Add new order to history
            var orders = GetOrderHistory();

            orders.Add(order);

            SaveOrderHistory(orders);

            // Clear shopping cart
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

        // Display customer order history
        public IActionResult History()
        {
            var orders = GetOrderHistory()
                .OrderByDescending(x => x.OrderDate)
                .ToList();

            return View(orders);
        }

        // Admin: all order records
        public IActionResult Manage()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
    }
}
