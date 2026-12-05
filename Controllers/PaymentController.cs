using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using TableTap.Models;
using System.Text.Json;

namespace TableTap.Controllers
{
    public class PaymentController : Controller
    {
        public IActionResult Index()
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

            if (order.PaymentStatus == "Paid")
            {
                return RedirectToAction("Success");
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Pay(string paymentMethod)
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

            if (order.PaymentStatus == "Paid")
            {
                return RedirectToAction("Success");
            }

            if (paymentMethod != "Credit Card" &&
                paymentMethod != "Debit Card")
            {
                TempData["Error"] = "Please select a payment method.";

                return RedirectToAction("Index");
            }

            // Simulated payment
            order.PaymentStatus = "Paid";

            // Update current order
            HttpContext.Session.SetString(
                "CurrentOrder",
                JsonSerializer.Serialize(order));

            // Save payment method
            HttpContext.Session.SetString(
                "PaymentMethod", paymentMethod);

            // Get order history
            var historyData = HttpContext.Session
                .GetString("OrderHistory");

            var orders = string.IsNullOrEmpty(historyData)
                ? new List<Order>()
                : JsonSerializer.Deserialize<List<Order>>(historyData)
                    ?? new List<Order>();

            // Find the order in history
            var existingOrder = orders
                .FirstOrDefault(x => x.Id == order.Id);

            if (existingOrder != null)
            {
                existingOrder.PaymentStatus = "Paid";
            }
            else
            {
                orders.Add(order);
            }

            // Save updated order history
            HttpContext.Session.SetString(
                "OrderHistory",
                JsonSerializer.Serialize(orders));

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            var orderData = HttpContext.Session
                .GetString("CurrentOrder");

            if (string.IsNullOrEmpty(orderData))
            {
                return RedirectToAction("Index", "Menu");
            }

            var order = JsonSerializer
                .Deserialize<Order>(orderData);

            if (order == null ||
                order.PaymentStatus != "Paid")
            {
                return RedirectToAction("Index");
            }

            ViewBag.PaymentMethod = HttpContext.Session
                .GetString("PaymentMethod");

            return View(order);
        }
    }
}