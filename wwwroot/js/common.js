export const $ = id => document.getElementById(id);

export function showError(msg) {
    const el = $("error");
    if (el) { el.textContent = msg; el.classList.remove("d-none"); } else alert(msg);
}

export function showImage(url) {
    const img = $("current-image");
    if (url && img) { img.src = url; img.classList.remove("d-none"); }
}

export function readForm(form) {
    const data = new FormData(form);
    const file = data.get("image");
    return {
        name: data.get("Name").trim(),
        description: data.get("Description").trim(),
        price: parseFloat(data.get("Price")),
        category: data.get("Category"),
        file: file && file.size ? file : null,
        imageUrl: data.get("ImageUrl") || null
    };
}

export function isValid(m) {
    if (!m.name || !m.description || isNaN(m.price) || !m.category) { showError("All fields required"); return false; }
    return true;
}

// Runs a Firebase action, then returns to the list with a flash message.
export async function run(action, message) {
    try {
        await action();
        sessionStorage.setItem("message", message);
        location.href = "/Menu/Manage";
    } catch (e) {
        console.error(e);
        showError(e.message);
    }
}

// Sends English text to TranslationController (Google Cloud Translation API).
// Returns the French text, or null if the translation failed.
export async function translateTexts(texts) {
    try {
        const res = await fetch("/Translation/Translate", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ texts: texts })
        });
        const data = await res.json();
        if (!res.ok) {
            console.error(data.error);
            return null;
        }
        return data.texts;
    } catch (e) {
        console.error(e);
        return null;
    }
}
