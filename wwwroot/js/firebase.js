import { initializeApp } from "https://www.gstatic.com/firebasejs/9.6.10/firebase-app.js";
import { getAuth } from "https://www.gstatic.com/firebasejs/9.6.10/firebase-auth.js";
import { getDatabase, ref } from "https://www.gstatic.com/firebasejs/9.6.10/firebase-database.js";
import {
    getStorage,
    ref as storageRef,
    uploadBytes,
    getDownloadURL,
    deleteObject
} from "https://www.gstatic.com/firebasejs/9.6.10/firebase-storage.js";
import { firebaseConfig } from "./firebase-config.local.js";

const app = initializeApp(firebaseConfig);
export const auth = getAuth(app);
export const db = getDatabase(app);
export const storage = getStorage(app);
export const menuItemsRef = ref(db, "menuItems");
export const menuItemRef = (id) => ref(db, `menuItems/${id}`);
export const ordersRef = ref(db, "orders");
export const orderRef = (id) => ref(db, `orders/${id}`);

export async function uploadImage(file) {
    const r = storageRef(storage, `menu_images/${crypto.randomUUID()}`);
    await uploadBytes(r, file);
    return getDownloadURL(r);
}

export async function deleteImage(url) {
    if (!url) return;
    try {
        await deleteObject(storageRef(storage, url));
    } catch (e) {
        console.warn("Image delete failed", e);
    }
}
