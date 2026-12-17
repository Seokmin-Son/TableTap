import { auth } from "./firebase.js";
import {
    onAuthStateChanged,
    signOut
} from "https://www.gstatic.com/firebasejs/9.6.10/firebase-auth.js";

onAuthStateChanged(auth, function (user) {
    if (user) {
        document.getElementById("userEmail").textContent = user.email;
    } else {
        window.location.href = "/Account/Logout";
    }
});

document.getElementById("logoutButton").addEventListener("click", async function () {
    await signOut(auth);
    window.location.href = "/Account/Logout";
});