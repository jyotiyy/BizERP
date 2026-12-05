
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { login } from "../../services/auth";

export default function Login() {
    const [email, setEmail] = useState("admin@bizerp.com");
    const [password, setPassword] = useState("BizERP@123");
    const [err, setErr] = useState("");

    const nav = useNavigate();

    return (
        <div className="min-h-screen grid place-items-center bg-slate-100">
            <form
                className="bg-white p-8 rounded-xl shadow w-full max-w-md"
                onSubmit={async (e) => {
                    e.preventDefault();
                    setErr("");

                    try {
                        await login(email, password);
                        nav("/dashboard");
                    } catch {
                        setErr("Invalid credentials");
                    }
                }}
            >
                <h1 className="text-3xl font-bold mb-2">
                    BizERP
                </h1>

                <p className="text-slate-500 mb-6">
                    Business ERP Portal
                </p>

                {err && (
                    <div className="bg-red-50 text-red-700 p-3 rounded mb-4">
                        {err}
                    </div>
                )}

                <label className="block mb-3">
                    Email

                    <input
                        className="w-full border rounded p-2 mt-1"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                    />
                </label>

                <label className="block mb-5">
                    Password

                    <input
                        type="password"
                        className="w-full border rounded p-2 mt-1"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                    />
                </label>

                <button className="w-full bg-slate-900 text-white rounded p-2">
                    Sign in
                </button>
            </form>
        </div>
    );
}
