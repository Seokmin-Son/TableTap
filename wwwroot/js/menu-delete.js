import { get, remove } from "https://www.gstatic.com/firebasejs/9.6.10/firebase-database.js";
import { menuItemRef, deleteImage } from "./firebase.js";
import { $, run, showError, showImage } from "./common.js";

const form = $("delete-form");
const id = form.dataset.id;
let current = null;

get(menuItemRef(id)).then(snap => {
    current = snap.val();
    if (!current) return showError("Menu item not found");
    $("menu-name").textContent = `${current.name} ($${current.price})`;
    showImage(current.imageUrl);
}).catch(e => showError(e.message));

form.addEventListener("submit", e => {
    e.preventDefault();
    if (!current) return;
    run(async () => {
        await deleteImage(current.imageUrl);
        await remove(menuItemRef(id));
    }, "Menu item deleted");
});
