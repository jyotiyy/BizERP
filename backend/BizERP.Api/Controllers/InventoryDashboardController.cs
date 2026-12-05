
using BizERP.Application.DTOs;
using BizERP.Infrastructure.Data;
using BizERP.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BizERP.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class InventoryDashboardController(BizErpDbContext db) : ControllerBase
{
    [HttpGet("inventory")]
    [Authorize(Roles = "Admin,Manager,Inventory,Sales")]
    public async Task<IActionResult> Inventory(CancellationToken ct)
    {
        var d = await db.InventoryStocks
            .AsNoTracking()
            .Include(x => x.Product)
            .Include(x => x.Warehouse)
            .Select(x => new StockDto(
                x.Id,
                x.ProductId,
                x.Product.SKU,
                x.Product.Name,
                x.WarehouseId,
                x.Warehouse.Name,
                x.Quantity,
                x.ReservedQuantity,
                x.Quantity - x.ReservedQuantity,
                x.Product.ReorderLevel,
                (x.Quantity <= x.Product.ReorderLevel ? "Low" : "Healthy")))
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data = d
        });
    }

    [HttpGet("inventory/low-stock")]
    [Authorize(Roles = "Admin,Manager,Inventory,Sales")]
    public async Task<IActionResult> Low(CancellationToken ct)
    {
        var data = await db.Products
            .AsNoTracking()
            .Where(x => x.QuantityInStock <= x.ReorderLevel)
            .Select(x => new
            {
                x.Id,
                x.SKU,
                x.Name,
                x.QuantityInStock,
                x.ReorderLevel
            })
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data
        });
    }

    [HttpGet("inventory/transactions")]
    [Authorize(Roles = "Admin,Manager,Inventory")]
    public async Task<IActionResult> Transactions(CancellationToken ct)
    {
        var d = await db.InventoryTransactions
            .AsNoTracking()
            .Include(x => x.Product)
            .Include(x => x.Warehouse)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new InventoryTransactionDto(
                x.Id,
                x.ProductId,
                x.Product.Name,
                x.WarehouseId,
                x.Warehouse.Name,
                x.TransactionType.ToString(),
                x.Quantity,
                x.ReferenceType,
                x.ReferenceId,
                x.Notes,
                x.CreatedAt))
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data = d
        });
    }

    [HttpPost("inventory/adjust")]
    [Authorize(Roles = "Admin,Manager,Inventory")]
    public async Task<IActionResult> Adjust(
        AdjustStockRequest r,
        CancellationToken ct)
    {
        var s = await db.InventoryStocks
            .FirstOrDefaultAsync(
                x => x.ProductId == r.ProductId &&
                     x.WarehouseId == r.WarehouseId,
                ct);

        if (s is null)
            return NotFound();

        if (s.Quantity + r.Quantity < 0)
        {
            return Conflict(new
            {
                success = false,
                message = "Adjustment would create negative stock."
            });
        }

        s.Quantity += r.Quantity;

        var p = await db.Products.FindAsync([r.ProductId], ct);

        if (p is not null)
            p.QuantityInStock = Math.Max(0, p.QuantityInStock + r.Quantity);

        db.InventoryTransactions.Add(new InventoryTransaction
        {
            ProductId = r.ProductId,
            WarehouseId = r.WarehouseId,
            Quantity = r.Quantity,
            TransactionType = InventoryTransactionType.Adjustment,
            Notes = r.Notes
        });

        await db.SaveChangesAsync(ct);

        return Ok(new
        {
            success = true
        });
    }

    [HttpGet("dashboard/summary")]
    public async Task<IActionResult> Summary(CancellationToken ct)
    {
        var s = new DashboardSummaryDto(
            await db.SalesOrders
                .Where(x => x.Status == SalesOrderStatus.Completed)
                .SumAsync(x => (decimal?)x.TotalAmount, ct) ?? 0,

            await db.PurchaseOrders
                .Where(x => x.Status == PurchaseOrderStatus.Received)
                .SumAsync(x => (decimal?)x.TotalAmount, ct) ?? 0,

            await db.Customers.CountAsync(x => x.IsActive, ct),

            await db.Products.CountAsync(x => x.IsActive, ct),

            await db.Employees.CountAsync(x => x.IsActive, ct),

            await db.InventoryStocks
                .Include(x => x.Product)
                .SumAsync(
                    x => (decimal?)(x.Quantity * x.Product.CostPrice),
                    ct) ?? 0,

            await db.Products.CountAsync(
                x => x.QuantityInStock <= x.ReorderLevel,
                ct),

            await db.PurchaseOrders.CountAsync(
                x => x.Status == PurchaseOrderStatus.Submitted ||
                     x.Status == PurchaseOrderStatus.Approved,
                ct),

            await db.SalesOrders.CountAsync(
                x => x.Status == SalesOrderStatus.Draft ||
                     x.Status == SalesOrderStatus.Processing,
                ct)
        );

        return Ok(new
        {
            success = true,
            data = s
        });
    }

    [HttpGet("dashboard/sales-chart")]
    public async Task<IActionResult> SalesChart(CancellationToken ct)
    {
        var d = await db.SalesOrders
            .Where(x => x.Status == SalesOrderStatus.Completed)
            .GroupBy(x => x.OrderDate.Date)
            .OrderBy(x => x.Key)
            .Select(g => new
            {
                date = g.Key.ToString("yyyy-MM-dd"),
                total = g.Sum(x => x.TotalAmount)
            })
            .Take(30)
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data = d
        });
    }

    [HttpGet("dashboard/purchase-chart")]
    public async Task<IActionResult> PurchaseChart(CancellationToken ct)
    {
        var d = await db.PurchaseOrders
            .Where(x => x.Status == PurchaseOrderStatus.Received)
            .GroupBy(x => x.OrderDate.Date)
            .OrderBy(x => x.Key)
            .Select(g => new
            {
                date = g.Key.ToString("yyyy-MM-dd"),
                total = g.Sum(x => x.TotalAmount)
            })
            .Take(30)
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data = d
        });
    }

    [HttpGet("dashboard/top-products")]
    public async Task<IActionResult> TopProducts(CancellationToken ct)
    {
        var d = await db.SalesOrderItems
            .GroupBy(x => new
            {
                x.ProductId,
                x.Product.Name
            })
            .Select(g => new
            {
                product = g.Key.Name,
                quantity = g.Sum(x => x.Quantity),
                revenue = g.Sum(x => x.Total)
            })
            .OrderByDescending(x => x.quantity)
            .Take(10)
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data = d
        });
    }
}
