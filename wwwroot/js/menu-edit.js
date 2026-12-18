import { get, set } from "https://www.gstatic.com/firebasejs/9.6.10/firebase-database.js";
import { menuItemRef, uploadImage, deleteImage } from "./firebase.js";
import { $, readForm, isValid, run, showError, showImage } from "./common.js";

const form = $("edit-form");
const id = form.dataset.id;
let current = null;

get(menuItemRef(id)).then(snap => {
    current = snap.val();
    if (!current) return showError("Menu item not found");
    form.elements["Name"].value = current.name ?? "";
    form.elements["Description"].value = current.description ?? "";
    form.elements["Price"].value = current.price ?? "";
    form.elements["Category"].value = current.category ?? "";
    form.elements["ImageUrl"].value = current.imageUrl ?? "";
    showImage(current.imageUrl);
}).catch(e => showError(e.message));

form.addEventListener("submit", e => {
    e.preventDefault();
    if (!current) return;
    const m = readForm(form);
    if (!isValid(m)) return;
    run(async () => {
        let imageUrl = m.imageUrl || current.imageUrl || null;
        if (m.file) {
            imageUrl = await uploadImage(m.file);
            await deleteImage(current.imageUrl);
        }
        await set(menuItemRef(id), { id, name: m.name, description: m.description, price: m.price, category: m.category, imageUrl });
    }, "Menu item updated!");
});
