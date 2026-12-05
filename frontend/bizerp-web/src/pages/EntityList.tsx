
import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { api } from "../api/client";

const configs: any = {
    employees: {
        url: "/employees",
        title: "Employees",
        cols: [
            "employeeCode",
            "firstName",
            "lastName",
            "email",
            "department",
            "position",
            "isActive"
        ]
    },
    customers: {
        url: "/customers",
        title: "Customers",
        cols: [
            "customerCode",
            "name",
            "email",
            "phone",
            "city",
            "country",
            "isActive"
        ]
    },
    suppliers: {
        url: "/suppliers",
        title: "Suppliers",
        cols: [
            "supplierCode",
            "name",
            "email",
            "phone",
            "city",
            "country",
            "isActive"
        ]
    },
    products: {
        url: "/products",
        title: "Products",
        cols: [
            "sku",
            "name",
            "category",
            "costPrice",
            "sellingPrice",
            "quantityInStock",
            "reorderLevel"
        ]
    },
    inventory: {
        url: "/inventory",
        title: "Inventory",
        cols: [
            "sku",
            "product",
            "warehouse",
            "quantity",
            "reservedQuantity",
            "available",
            "status"
        ]
    },
    sales: {
        url: "/sales",
        title: "Sales Orders",
        cols: [
            "orderNumber",
            "customer",
            "orderDate",
            "status",
            "subTotal",
            "totalAmount"
        ]
    },
    purchases: {
        url: "/purchases",
        title: "Purchase Orders",
        cols: [
            "purchaseOrderNumber",
            "supplier",
            "orderDate",
            "status",
            "subTotal",
            "totalAmount"
        ]
    }
};

export default function EntityList({ kind }: { kind: string }) {
    const params = useParams();
    const type = params.type;

    const cfg = kind === "report"
        ? {
            url: `/reports/${type}`,
            title: `${type} report`,
            cols: []
        }
        : configs[kind];

    const [data, setData] = useState<any[]>([]);
    const [q, setQ] = useState("");

    useEffect(() => {
        api.get(cfg.url, {
            params: q ? { search: q } : undefined
        })
            .then((r) => setData(r.data.data || []))
            .catch(() => setData([]));
    }, [cfg.url]);

    return (
        <div>
            <div className="flex items-center justify-between mb-5">
                <h2 className="text-2xl font-bold">
                    {cfg.title}
                </h2>

                {cfg.url.startsWith("/reports") ? null : (
                    <input
                        className="border rounded px-3 py-2"
                        placeholder="Search..."
                        value={q}
                        onChange={(e) => setQ(e.target.value)}
                    />
                )}
            </div>

            <div className="bg-white rounded-xl border overflow-auto">
                <table className="min-w-full text-sm">
                    <thead className="bg-slate-50">
                        <tr>
                            {(cfg.cols.length
                                ? cfg.cols
                                : Object.keys(data[0] || {})
                            ).map((c: string) => (
                                <th
                                    className="text-left p-3 capitalize"
                                    key={c}
                                >
                                    {c.replace(/([A-Z])/g, " $1")}
                                </th>
                            ))}
                        </tr>
                    </thead>

                    <tbody>
                        {data.map((r, i) => (
                            <tr className="border-t" key={i}>
                                {(cfg.cols.length
                                    ? cfg.cols
                                    : Object.keys(r)
                                ).map((c: string) => (
                                    <td className="p-3" key={c}>
                                        {typeof r[c] === "object"
                                            ? JSON.stringify(r[c])
                                            : String(r[c] ?? "")}
                                    </td>
                                ))}
                            </tr>
                        ))}
                    </tbody>
                </table>

                {!data.length && (
                    <div className="p-10 text-center text-slate-500">
                        No records found.
                    </div>
                )}
            </div>
        </div>
    );
}
