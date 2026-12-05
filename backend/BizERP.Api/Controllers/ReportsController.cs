
using BizERP.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BizERP.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Manager,Sales,Procurement,Inventory")]
[Route("api/reports")]
public class ReportsController(BizErpDbContext db) : ControllerBase
{
    [HttpGet("sales")]
    public async Task<IActionResult> Sales(
        DateTime? startDate,
        DateTime? endDate,
        int? customerId,
        string? status,
        CancellationToken ct)
    {
        var q = db.SalesOrders
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Items)
                .ThenInclude(i => i.Product)
            .AsQueryable();

        if (startDate.HasValue)
            q = q.Where(x => x.OrderDate >= startDate);

        if (endDate.HasValue)
            q = q.Where(x => x.OrderDate < endDate.Value.AddDays(1));

        if (customerId.HasValue)
            q = q.Where(x => x.CustomerId == customerId);

        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(x => x.Status.ToString() == status);

        var data = await q
            .OrderByDescending(x => x.OrderDate)
            .Select(x => new
            {
                x.OrderNumber,
                customer = x.Customer.Name,
                date = x.OrderDate,
                items = x.Items.Count,
                x.SubTotal,
                x.TaxAmount,
                x.DiscountAmount,
                x.TotalAmount,
                status = x.Status.ToString()
            })
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data
        });
    }

    [HttpGet("purchases")]
    public async Task<IActionResult> Purchases(
        DateTime? startDate,
        DateTime? endDate,
        int? supplierId,
        string? status,
        CancellationToken ct)
    {
        var q = db.PurchaseOrders
            .AsNoTracking()
            .Include(x => x.Supplier)
            .Include(x => x.Items)
            .AsQueryable();

        if (startDate.HasValue)
            q = q.Where(x => x.OrderDate >= startDate);

        if (endDate.HasValue)
            q = q.Where(x => x.OrderDate < endDate.Value.AddDays(1));

        if (supplierId.HasValue)
            q = q.Where(x => x.SupplierId == supplierId);

        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(x => x.Status.ToString() == status);

        var data = await q
            .OrderByDescending(x => x.OrderDate)
            .Select(x => new
            {
                x.PurchaseOrderNumber,
                supplier = x.Supplier.Name,
                date = x.OrderDate,
                items = x.Items.Count,
                x.SubTotal,
                x.TaxAmount,
                x.DiscountAmount,
                x.TotalAmount,
                status = x.Status.ToString()
            })
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data
        });
    }

    [HttpGet("inventory")]
    public async Task<IActionResult> Inventory(CancellationToken ct)
    {
        var data = await db.InventoryStocks
            .AsNoTracking()
            .Include(x => x.Product)
            .Include(x => x.Warehouse)
            .Select(x => new
            {
                x.Product.SKU,
                product = x.Product.Name,
                category = x.Product.Category.Name,
                warehouse = x.Warehouse.Name,
                quantity = x.Quantity,
                reserved = x.ReservedQuantity,
                available = x.Quantity - x.ReservedQuantity,
                reorderLevel = x.Product.ReorderLevel,
                status = x.Quantity <= x.Product.ReorderLevel
                    ? "Low"
                    : "Healthy"
            })
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data
        });
    }

    [HttpGet("employees")]
    public async Task<IActionResult> Employees(CancellationToken ct)
    {
        var data = await db.Employees
            .AsNoTracking()
            .Select(x => new
            {
                x.EmployeeCode,
                name = x.FirstName + " " + x.LastName,
                x.Department,
                x.Position,
                x.HireDate,
                status = x.IsActive ? "Active" : "Inactive"
            })
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data
        });
    }
}
