
using BizERP.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BizERP.Infrastructure.Data;

public class BizErpDbContext(
    DbContextOptions<BizErpDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Supplier> Suppliers => Set<Supplier>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    public DbSet<InventoryStock> InventoryStocks => Set<InventoryStock>();

    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();

    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();

    public DbSet<SalesOrderItem> SalesOrderItems => Set<SalesOrderItem>();

    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();

    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(x => x.Email).IsUnique();

        b.Entity<Role>().HasIndex(x => x.Name).IsUnique();

        b.Entity<Employee>().HasIndex(x => x.EmployeeCode).IsUnique();
        b.Entity<Employee>().HasIndex(x => x.Email).IsUnique();

        b.Entity<Customer>().HasIndex(x => x.CustomerCode).IsUnique();

        b.Entity<Supplier>().HasIndex(x => x.SupplierCode).IsUnique();

        b.Entity<Product>().HasIndex(x => x.SKU).IsUnique();

        b.Entity<Warehouse>().HasIndex(x => x.Code).IsUnique();

        b.Entity<SalesOrder>().HasIndex(x => x.OrderNumber).IsUnique();

        b.Entity<PurchaseOrder>().HasIndex(x => x.PurchaseOrderNumber).IsUnique();

        foreach (var t in new[]
        {
            typeof(Employee),
            typeof(Customer),
            typeof(Supplier),
            typeof(Product),
            typeof(User),
            typeof(SalesOrder),
            typeof(PurchaseOrder)
        })
        {
        }

        b.Entity<Product>()
            .Property(x => x.CostPrice)
            .HasPrecision(18, 2);

        b.Entity<Product>()
            .Property(x => x.SellingPrice)
            .HasPrecision(18, 2);

        b.Entity<Product>()
            .Property(x => x.QuantityInStock)
            .HasPrecision(18, 3);

        b.Entity<Product>()
            .Property(x => x.ReorderLevel)
            .HasPrecision(18, 3);

        b.Entity<Employee>()
            .Property(x => x.Salary)
            .HasPrecision(18, 2);

        foreach (var e in b.Model.GetEntityTypes().Where(
            e => e.ClrType == typeof(SalesOrderItem)
              || e.ClrType == typeof(PurchaseOrderItem)))
        {
        }

        b.Entity<InventoryStock>()
            .HasIndex(x => new { x.ProductId, x.WarehouseId })
            .IsUnique();

        b.Entity<Product>()
            .HasOne(x => x.Category)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<User>()
            .HasOne(x => x.Role)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<SalesOrder>()
            .HasOne(x => x.Customer)
            .WithMany(x => x.SalesOrders)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<SalesOrderItem>()
            .HasOne(x => x.SalesOrder)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.SalesOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<SalesOrderItem>()
            .HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<PurchaseOrder>()
            .HasOne(x => x.Supplier)
            .WithMany(x => x.PurchaseOrders)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<PurchaseOrderItem>()
            .HasOne(x => x.PurchaseOrder)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<PurchaseOrderItem>()
            .HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<InventoryStock>()
            .HasOne(x => x.Product)
            .WithMany(x => x.InventoryStocks)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<InventoryTransaction>()
            .HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<InventoryTransaction>()
            .HasOne(x => x.Warehouse)
            .WithMany()
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<InventoryStock>()
            .HasOne(x => x.Warehouse)
            .WithMany(x => x.InventoryStocks)
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
