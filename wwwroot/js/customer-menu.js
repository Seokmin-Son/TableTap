import { onValue } from "https://www.gstatic.com/firebasejs/9.6.10/firebase-database.js";
import { menuItemsRef } from "./firebase.js";
import { $, showError } from "./common.js";

const template = $("menu-card-template");

// The card markup lives in Views/Menu/Index.cshtml; here we only fill it in.
function buildCard(m, key) {
    const card = template.content.cloneNode(true);
    const field = name => card.querySelector(`[data-field="${name}"]`);

    field("name").textContent = m.name;
    field("category").textContent = m.category;
    field("description").textContent = m.description;
    field("price").textContent = Number(m.price).toFixed(2);

    if (m.imageUrl) {
        const img = field("image");
        img.src = m.imageUrl;
        img.alt = m.name ?? "";
        img.classList.remove("d-none");
    }

    // Values sent to CartController.Add
    field("id").value = m.id ?? key;
    field("name-input").value = m.name;
    field("price-input").value = m.price;

    return card;
}

onValue(menuItemsRef, snapshot => {
    const body = $("menu-cards");
    body.replaceChildren();
    snapshot.forEach(child => { body.appendChild(buildCard(child.val(), child.key)); });
}, e => showError(e.message));
