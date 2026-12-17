import { auth } from "./firebase.js";
import {
    signInWithEmailAndPassword
} from "https://www.gstatic.com/firebasejs/9.6.10/firebase-auth.js";

const loginForm = document.getElementById("login-form");
const messageDiv = document.getElementById("message");
const submitButton = loginForm.querySelector("button[type='submit']");

loginForm.addEventListener("submit", async function (event) {
    event.preventDefault();

    const email = document.getElementById("Email").value.trim();
    const password = document.getElementById("Password").value;

    messageDiv.textContent = "";
    submitButton.disabled = true;

    try {
        await signInWithEmailAndPassword(auth, email, password);
        window.location.href = "/Admin/Index";
    } catch (error) {
        messageDiv.textContent = error.message;
        submitButton.disabled = false;
    }
});
