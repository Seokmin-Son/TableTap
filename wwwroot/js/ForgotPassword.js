import { auth } from "./firebase.js";
import {
    sendPasswordResetEmail
} from "https://www.gstatic.com/firebasejs/9.6.10/firebase-auth.js";

const forgotForm = document.getElementById("forgot-form");
const messageDiv = document.getElementById("message");
const submitButton = forgotForm.querySelector("button[type='submit']");

forgotForm.addEventListener("submit", async function (event) {
    event.preventDefault();

    const email = document.getElementById("Email").value.trim();

    messageDiv.textContent = "";
    submitButton.disabled = true;

    try {
        await sendPasswordResetEmail(auth, email, {
            url: window.location.origin + "/Account/Login"
        });
        messageDiv.textContent = "Reset email sent. Check your inbox.";
    } catch (error) {
        messageDiv.textContent = error.message;
        submitButton.disabled = false;
    }
});