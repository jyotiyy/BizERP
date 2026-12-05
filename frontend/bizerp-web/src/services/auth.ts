
import { api } from "../api/client";
import type { User } from "../types";

export async function login(email: string, password: string) {
    const r = await api.post("/auth/login", {
        email,
        password
    });

    localStorage.setItem(
        "bizerp_token",
        r.data.data.token
    );

    localStorage.setItem(
        "bizerp_user",
        JSON.stringify({
            id: r.data.data.userId,
            name: r.data.data.name,
            email,
            role: r.data.data.role
        })
    );

    return r.data.data;
}

export function user(): User | null {
    const x = localStorage.getItem("bizerp_user");

    return x ? JSON.parse(x) : null;
}

export function logout() {
    localStorage.clear();
    window.location.href = "/login";
}
