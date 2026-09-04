# API
Base URL: `/api`

Swagger: `/swagger`

Authentication: send `Authorization: Bearer <JWT>` after `POST /api/auth/login`.

## Auth
- `POST /api/auth/login` — anonymous; body `{email,password}`.
- `GET /api/auth/me` — authenticated.

## CRUD
- `GET/POST/PUT/DELETE /api/employees[/id]`
- `GET/POST/PUT/DELETE /api/customers[/id]`
- `GET/POST/PUT/DELETE /api/suppliers[/id]`
- `GET/POST/PUT/DELETE /api/products[/id]`
- `GET/POST/PUT/DELETE /api/categories[/id]`
- `GET/POST/PUT/DELETE /api/warehouses[/id]`

List endpoints accept `search`, `page`, and `pageSize` where applicable.

## Inventory
- `GET /api/inventory`
- `GET /api/inventory/low-stock`
- `GET /api/inventory/transactions`
- `POST /api/inventory/adjust`

## Sales
- `GET /api/sales`
- `GET /api/sales/{id}`
- `POST /api/sales`
- `POST /api/sales/{id}/confirm`
- `POST /api/sales/{id}/cancel`

## Procurement
- `GET /api/purchases`
- `GET /api/purchases/{id}`
- `POST /api/purchases`
- `POST /api/purchases/{id}/approve`
- `POST /api/purchases/{id}/receive`
- `POST /api/purchases/{id}/cancel`

## Dashboard
- `GET /api/dashboard/summary`
- `GET /api/dashboard/sales-chart`
- `GET /api/dashboard/purchase-chart`
- `GET /api/dashboard/top-products`

## Reports
- `GET /api/reports/sales`
- `GET /api/reports/purchases`
- `GET /api/reports/inventory`
- `GET /api/reports/employees`

Report filters include date ranges and relevant customer/supplier/status filters.
