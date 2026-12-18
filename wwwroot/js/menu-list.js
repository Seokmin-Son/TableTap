import { onValue } from "https://www.gstatic.com/firebasejs/9.6.10/firebase-database.js";
import { menuItemsRef } from "./firebase.js";
import { $, showError } from "./common.js";

const msg = sessionStorage.getItem("message");
if (msg) { $("message").textContent = msg; $("message").classList.remove("d-none"); sessionStorage.removeItem("message"); }

const template = $("menu-row-template");

// The row markup lives in Views/Menu/Manage.cshtml; here we only fill it in.
function buildRow(m, key) {
    const row = template.content.cloneNode(true);
    const id = encodeURIComponent(m.id ?? key);
    const field = name => row.querySelector(`[data-field="${name}"]`);

    field("name").textContent = m.name;
    field("category").textContent = m.category;
    field("description").textContent = m.description;
    field("price").textContent = m.price;

    if (m.imageUrl) {
        const img = field("image");
        img.src = m.imageUrl;
        img.alt = m.name ?? "";
        img.classList.remove("d-none");
    }

    for (const action of ["edit", "delete"]) {
        const link = field(action);
        link.href = link.dataset.url.replace("__ID__", id);
    }
    return row;
}

onValue(menuItemsRef, snapshot => {
    const body = $("menu-body");
    body.replaceChildren();
    snapshot.forEach(child => { body.appendChild(buildRow(child.val(), child.key)); });
}, e => showError(e.message));
