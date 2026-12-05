
using BizERP.Application.Services;
using BizERP.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BizERP.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(BizErpDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Roles.AnyAsync())
        {
            var roles = new[]
            {
                new Role { Name = "Admin", Description = "Full access" },
                new Role { Name = "Manager" },
                new Role { Name = "Sales" },
                new Role { Name = "Procurement" },
                new Role { Name = "Inventory" },
                new Role { Name = "Employee" }
            };

            db.Roles.AddRange(roles);
            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync())
        {
            var roles = await db.Roles.ToDictionaryAsync(x => x.Name);

            string pw = PasswordHasher.Hash("BizERP@123");

            var names = new[]
            {
                ("admin", "Admin"),
                ("manager", "Manager"),
                ("sales", "Sales"),
                ("procurement", "Procurement"),
                ("inventory", "Inventory"),
                ("employee", "Employee")
            };

            foreach (var (n, r) in names)
            {
                db.Users.Add(new User
                {
                    FirstName = n[0..1].ToUpper() + n[1..],
                    LastName = "User",
                    Email = n + "@bizerp.com",
                    PasswordHash = pw,
                    RoleId = roles[r].Id
                });
            }

            await db.SaveChangesAsync();
        }

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                Enumerable.Range(1, 5).Select(i => new Category
                {
                    Name = $"Category {i}",
                    Description = $"Sample category {i}"
                }));

            db.Warehouses.AddRange(
                new Warehouse
                {
                    Code = "WH-01",
                    Name = "Main Warehouse",
                    Location = "Chennai"
                },
                new Warehouse
                {
                    Code = "WH-02",
                    Name = "Secondary Warehouse",
                    Location = "Bengaluru"
                });

            await db.SaveChangesAsync();

            for (int i = 1; i <= 30; i++)
            {
                db.Products.Add(new Product
                {
                    SKU = $"SKU-{i:000}",
                    Name = $"Product {i}",
                    CategoryId = ((i - 1) % 5) + 1,
                    CostPrice = 100 + i,
                    SellingPrice = 150 + i,
                    QuantityInStock = 100,
                    ReorderLevel = 20,
                    Unit = "pcs"
                });
            }

            await db.SaveChangesAsync();

            var wh = await db.Warehouses.ToListAsync();
            var ps = await db.Products.ToListAsync();

            foreach (var p in ps)
            {
                db.InventoryStocks.Add(new InventoryStock
                {
                    ProductId = p.Id,
                    WarehouseId = wh[p.Id % 2].Id,
                    Quantity = 100,
                    ReservedQuantity = 0
                });
            }

            await db.SaveChangesAsync();
        }

        if (!await db.Employees.AnyAsync())
        {
            for (int i = 1; i <= 10; i++)
            {
                db.Employees.Add(new Employee
                {
                    EmployeeCode = $"EMP-{i:000}",
                    FirstName = $"Employee{i}",
                    LastName = "Demo",
                    Email = $"employee{i}@example.com",
                    Department = i % 2 == 0 ? "Sales" : "Operations",
                    Position = "Associate",
                    HireDate = DateTime.UtcNow.AddYears(-i),
                    Salary = 30000 + i * 1000
                });
            }

            await db.SaveChangesAsync();
        }

        if (!await db.Customers.AnyAsync())
        {
            for (int i = 1; i <= 10; i++)
            {
                db.Customers.Add(new Customer
                {
                    CustomerCode = $"CUS-{i:000}",
                    Name = $"Customer {i}",
                    Email = $"customer{i}@example.com",
                    City = "Chennai",
                    Country = "India"
                });
            }

            await db.SaveChangesAsync();
        }

        if (!await db.Suppliers.AnyAsync())
        {
            for (int i = 1; i <= 10; i++)
            {
                db.Suppliers.Add(new Supplier
                {
                    SupplierCode = $"SUP-{i:000}",
                    Name = $"Supplier {i}",
                    Email = $"supplier{i}@example.com",
                    City = "Chennai",
                    Country = "India"
                });
            }

            await db.SaveChangesAsync();
        }
    }
}
