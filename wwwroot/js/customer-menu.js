import { onValue } from "https://www.gstatic.com/firebasejs/9.6.10/firebase-database.js";
import { menuItemsRef } from "./firebase.js";
import { $, showError, translateTexts } from "./common.js";

const template = $("menu-card-template");

// Saved language from the English / Français buttons (translate-page.js)
const language = sessionStorage.getItem("language") ?? "en";

let items = [];        // menu items from Firebase
let french = [];       // French name/category/description for each item
let addText = "Add to Cart";

// The card markup lives in Views/Menu/Index.cshtml; here we only fill it in.
function buildCard(m, key, fr) {
    const card = template.content.cloneNode(true);
    const field = name => card.querySelector(`[data-field="${name}"]`);

    // Show French text when it is selected, otherwise the original English.
    field("name").textContent = fr ? fr.name : m.name;
    field("category").textContent = fr ? fr.category : m.category;
    field("description").textContent = fr ? fr.description : m.description;
    field("price").textContent = Number(m.price).toFixed(2);
    card.querySelector("button").textContent = addText;

    if (m.imageUrl) {
        const img = field("image");
        img.src = m.imageUrl;
        img.alt = m.name ?? "";
        img.classList.remove("d-none");
    }

    // Values sent to CartController.Add (always the original English)
    field("id").value = m.id ?? key;
    field("name-input").value = m.name;
    field("price-input").value = m.price;

    return card;
}

function render(useFrench) {
    const body = $("menu-cards");
    body.replaceChildren();
    items.forEach((item, i) => {
        const fr = useFrench ? french[i] : null;
        body.appendChild(buildCard(item.m, item.key, fr));
    });
}

// Sends names, categories and descriptions to TranslationController.
async function translateMenu() {
    if (items.length === 0) { render(false); return; }

    const texts = [];
    items.forEach(item => {
        texts.push(item.m.name ?? "");
        texts.push(item.m.category ?? "");
        texts.push(item.m.description ?? "");
    });
    texts.push("Add to Cart");

    const data = await translateTexts(texts);
    if (!data) {
        addText = "Add to Cart";
        render(false);
        $("translate-error").classList.remove("d-none");
        return;
    }

    french = [];
    items.forEach((item, i) => {
        french.push({ name: data[i * 3], category: data[i * 3 + 1], description: data[i * 3 + 2] });
    });
    addText = data[data.length - 1];
    render(true);
}

onValue(menuItemsRef, snapshot => {
    items = [];
    snapshot.forEach(child => { items.push({ key: child.key, m: child.val() }); });

    if (language === "fr") translateMenu();
    else render(false);
}, e => showError(e.message));
