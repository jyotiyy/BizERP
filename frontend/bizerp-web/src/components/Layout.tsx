
import { Link, Outlet, useLocation } from "react-router-dom";
import { logout, user } from "../services/auth";

const links = [
    ["/dashboard", "Dashboard"],
    ["/employees", "Employees"],
    ["/customers", "Customers"],
    ["/suppliers", "Suppliers"],
    ["/products", "Products"],
    ["/inventory", "Inventory"],
    ["/sales", "Sales"],
    ["/purchases", "Purchases"],
    ["/reports/sales", "Sales Report"],
    ["/reports/purchases", "Purchase Report"]
];

export default function Layout() {
    const u = user();
    const loc = useLocation();

    return (
        <div className="min-h-screen flex">
            <aside className="w-64 bg-slate-900 text-white p-5 hidden md:block">
                <h1 className="text-2xl font-bold mb-8">
                    BizERP
                </h1>

                <nav className="space-y-1">
                    {links.map(([p, n]) => (
                        <Link
                            key={p}
                            className={`block rounded px-3 py-2 ${
                                loc.pathname.startsWith(p)
                                    ? "bg-slate-700"
                                    : "hover:bg-slate-800"
                            }`}
                            to={p}
                        >
                            {n}
                        </Link>
                    ))}
                </nav>
            </aside>

            <main className="flex-1">
                <header className="h-16 bg-white border-b flex items-center justify-between px-6">
                    <div>
                        <b>{u?.name}</b>

                        <span className="ml-2 text-xs bg-slate-100 px-2 py-1 rounded">
                            {u?.role}
                        </span>
                    </div>

                    <button
                        onClick={logout}
                        className="text-sm text-red-600"
                    >
                        Logout
                    </button>
                </header>

                <section className="p-6">
                    <Outlet />
                </section>
            </main>
        </div>
    );
}
