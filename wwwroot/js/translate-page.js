import { $, translateTexts } from "./common.js";

// Saved language: "en" (default) or "fr"
const language = sessionStorage.getItem("language") ?? "en";

// Show which language is selected.
if (language === "fr") {
    $("french-button").classList.add("active");
} else {
    $("english-button").classList.add("active");
}

// Save the language and reload the page.
$("english-button").addEventListener("click", () => {
    sessionStorage.setItem("language", "en");
    location.reload();
});

$("french-button").addEventListener("click", () => {
    sessionStorage.setItem("language", "fr");
    location.reload();
});

// Translates every element marked with data-translate on this page.
async function translatePage() {
    if (language !== "fr") return;

    const elements = document.querySelectorAll("[data-translate]");
    if (elements.length === 0) return;

    const texts = [];
    elements.forEach(el => { texts.push(el.textContent.trim()); });

    const french = await translateTexts(texts);
    if (!french) {
        $("translate-error").classList.remove("d-none");
        return;
    }

    elements.forEach((el, i) => { el.textContent = french[i]; });
}

translatePage();
