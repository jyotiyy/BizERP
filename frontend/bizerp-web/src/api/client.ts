
import axios from "axios";

export const api = axios.create({
    baseURL: import.meta.env.VITE_API_URL || "https://localhost:7000/api"
});

api.interceptors.request.use((c) => {
    const t = localStorage.getItem("bizerp_token");

    if (t) {
        c.headers.Authorization = `Bearer ${t}`;
    }

    return c;
});

api.interceptors.response.use(
    (r) => r,
    (e) => {
        if (e.response?.status === 401) {
            localStorage.removeItem("bizerp_token");
            localStorage.removeItem("bizerp_user");
            window.location.href = "/login";
        }

        return Promise.reject(e);
    }
);
