import { push, set } from "https://www.gstatic.com/firebasejs/9.6.10/firebase-database.js";
import { menuItemsRef, uploadImage } from "./firebase.js";
import { $, readForm, isValid, run } from "./common.js";

const form = $("create-form");
form.addEventListener("submit", e => {
    e.preventDefault();
    const m = readForm(form);
    if (!isValid(m)) return;
    run(async () => {
        const newRef = push(menuItemsRef);
        const imageUrl = m.file ? await uploadImage(m.file) : m.imageUrl;
        await set(newRef, { id: newRef.key, name: m.name, description: m.description, price: m.price, category: m.category, imageUrl });
    }, "Menu item added!");
});
