# Database / SSMS

Database: `BizERPDb` on Microsoft SQL Server.

## SSMS
1. Open SSMS.
2. Choose Database Engine.
3. Use Windows Authentication.
4. Connect to `localhost`, `.\\SQLEXPRESS`, or `(localdb)\\MSSQLLocalDB`.
5. Run `database/scripts/CreateDatabase.sql` to create the schema, or let EF Core migrations create it once the migration exists in your development checkout.
6. Start the API to run the application seed initializer.
7. Refresh the `BizERPDb` node.

Important tables: `Users`, `Roles`, `Employees`, `Customers`, `Suppliers`, `Categories`, `Products`, `Warehouses`, `InventoryStocks`, `InventoryTransactions`, `SalesOrders`, `SalesOrderItems`, `PurchaseOrders`, `PurchaseOrderItems`.

The schema uses unique business keys such as SKU, customer/supplier codes and order numbers, restricted delete behavior for transactional foreign keys, and decimal precision suitable for money/quantity fields.
