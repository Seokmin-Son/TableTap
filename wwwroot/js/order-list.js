import { onValue } from "https://www.gstatic.com/firebasejs/9.6.10/firebase-database.js";
import { ordersRef } from "./firebase.js";
import { $, showError } from "./common.js";

const template = $("order-row-template");

// The row markup lives in Views/Order/Manage.cshtml; here we only fill it in.
function buildRow(o, key) {
    const row = template.content.cloneNode(true);
    const field = name => row.querySelector(`[data-field="${name}"]`);

    field("id").textContent = o.id ?? key;
    field("table").textContent = o.tableNumber;
    field("items").textContent = (o.items ?? []).map(i => `${i.name} x${i.quantity}`).join(", ");
    field("total").textContent = Number(o.totalAmount).toFixed(2);
    field("date").textContent = new Date(o.orderDate).toLocaleString();
    field("payment").textContent = o.paymentStatus;

    return row;
}

onValue(ordersRef, snapshot => {
    const body = $("orders-body");
    body.replaceChildren();
    snapshot.forEach(child => { body.appendChild(buildRow(child.val(), child.key)); });
}, e => showError(e.message));
