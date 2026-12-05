
import {
    BrowserRouter,
    Routes,
    Route,
    Navigate
} from "react-router-dom";

import Layout from "../components/Layout";
import Login from "../pages/auth/Login";
import Dashboard from "../pages/dashboard/Dashboard";
import EntityList from "../pages/EntityList";
import { user } from "../services/auth";

function Guard() {
    return user()
        ? <Layout />
        : <Navigate to="/login" replace />;
}

export default function AppRoutes() {
    return (
        <BrowserRouter>
            <Routes>
                <Route
                    path="/login"
                    element={<Login />}
                />

                <Route element={<Guard />}>
                    <Route
                        path="/"
                        element={<Navigate to="/dashboard" />}
                    />

                    <Route
                        path="/dashboard"
                        element={<Dashboard />}
                    />

                    {[
                        "employees",
                        "customers",
                        "suppliers",
                        "products",
                        "inventory",
                        "sales",
                        "purchases"
                    ].map((x) => (
                        <Route
                            key={x}
                            path={"/" + x}
                            element={<EntityList kind={x} />}
                        />
                    ))}

                    <Route
                        path="/reports/:type"
                        element={<EntityList kind="report" />}
                    />
                </Route>
            </Routes>
        </BrowserRouter>
    );
}
