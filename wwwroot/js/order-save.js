import { set } from "https://www.gstatic.com/firebasejs/9.6.10/firebase-database.js";
import { orderRef } from "./firebase.js";
import { $, showError } from "./common.js";

// Order data written into the page by the Razor view
const order = JSON.parse($("order-data").dataset.order);

// Same order ID every time, so a page refresh does not add a duplicate.
set(orderRef(order.Id), {
    id: order.Id,
    tableNumber: order.TableNumber,
    items: order.Items.map(i => ({ name: i.Name, price: i.Price, quantity: i.Quantity })),
    totalAmount: order.TotalAmount,
    orderDate: order.OrderDate,
    status: order.Status,
    paymentStatus: order.PaymentStatus
}).catch(e => showError(e.message));
