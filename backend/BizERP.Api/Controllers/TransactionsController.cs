
using System.Security.Claims;
using BizERP.Application.DTOs;
using BizERP.Application.Interfaces;
using BizERP.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BizERP.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class TransactionsController(
    ITransactionService service,
    BizErpDbContext db) : ControllerBase
{
    int UserId => int.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("sales")]
    public async Task<IActionResult> Sales(CancellationToken ct)
    {
        var d = await db.SalesOrders
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.OrderDate)
            .Select(x => new SalesOrderDto(
                x.Id,
                x.OrderNumber,
                x.CustomerId,
                x.Customer.Name,
                x.OrderDate,
                x.Status.ToString(),
                x.SubTotal,
                x.TaxAmount,
                x.DiscountAmount,
                x.TotalAmount,
                x.Items.Select(i => new OrderItemDto(
                    i.ProductId,
                    i.Product.SKU,
                    i.Product.Name,
                    i.Quantity,
                    i.UnitPrice,
                    i.Discount,
                    i.Tax,
                    i.Total))
                    .ToList()))
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data = d
        });
    }

    [HttpGet("sales/{id:int}")]
    public async Task<IActionResult> Sale(
        int id,
        CancellationToken ct)
    {
        var x = await db.SalesOrders
            .AsNoTracking()
            .Include(x => x.Customer)
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (x is null)
            return NotFound();

        return Ok(new
        {
            success = true,
            data = new SalesOrderDto(
                x.Id,
                x.OrderNumber,
                x.CustomerId,
                x.Customer.Name,
                x.OrderDate,
                x.Status.ToString(),
                x.SubTotal,
                x.TaxAmount,
                x.DiscountAmount,
                x.TotalAmount,
                x.Items.Select(i => new OrderItemDto(
                    i.ProductId,
                    i.Product.SKU,
                    i.Product.Name,
                    i.Quantity,
                    i.UnitPrice,
                    i.Discount,
                    i.Tax,
                    i.Total))
                    .ToList())
        });
    }

    [HttpPost("sales")]
    public async Task<IActionResult> CreateSale(
        CreateSaleRequest r,
        CancellationToken ct)
    {
        return Ok(new
        {
            success = true,
            data = await service.CreateSaleAsync(r, UserId, ct)
        });
    }

    [HttpPost("sales/{id:int}/confirm")]
    public async Task<IActionResult> ConfirmSale(
        int id,
        CancellationToken ct)
    {
        return await service.ConfirmSaleAsync(id, UserId, ct) is { } x
            ? Ok(new
            {
                success = true,
                data = x
            })
            : NotFound();
    }

    [HttpPost("sales/{id:int}/cancel")]
    public async Task<IActionResult> CancelSale(
        int id,
        CancellationToken ct)
    {
        var x = await db.SalesOrders.FindAsync([id], ct);

        if (x is null)
            return NotFound();

        x.Status = BizERP.Domain.Enums.SalesOrderStatus.Cancelled;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpGet("purchases")]
    public async Task<IActionResult> Purchases(CancellationToken ct)
    {
        var d = await db.PurchaseOrders
            .AsNoTracking()
            .Include(x => x.Supplier)
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.OrderDate)
            .Select(x => new PurchaseOrderDto(
                x.Id,
                x.PurchaseOrderNumber,
                x.SupplierId,
                x.Supplier.Name,
                x.OrderDate,
                x.ExpectedDate,
                x.Status.ToString(),
                x.SubTotal,
                x.TaxAmount,
                x.DiscountAmount,
                x.TotalAmount,
                x.Items.Select(i => new OrderItemDto(
                    i.ProductId,
                    i.Product.SKU,
                    i.Product.Name,
                    i.Quantity,
                    i.UnitCost,
                    i.Discount,
                    i.Tax,
                    i.Total))
                    .ToList()))
            .ToListAsync(ct);

        return Ok(new
        {
            success = true,
            data = d
        });
    }

    [HttpGet("purchases/{id:int}")]
    public async Task<IActionResult> Purchase(
        int id,
        CancellationToken ct)
    {
        var x = await db.PurchaseOrders
            .AsNoTracking()
            .Include(x => x.Supplier)
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (x is null)
            return NotFound();

        return Ok(new
        {
            success = true,
            data = new PurchaseOrderDto(
                x.Id,
                x.PurchaseOrderNumber,
                x.SupplierId,
                x.Supplier.Name,
                x.OrderDate,
                x.ExpectedDate,
                x.Status.ToString(),
                x.SubTotal,
                x.TaxAmount,
                x.DiscountAmount,
                x.TotalAmount,
                x.Items.Select(i => new OrderItemDto(
                    i.ProductId,
                    i.Product.SKU,
                    i.Product.Name,
                    i.Quantity,
                    i.UnitCost,
                    i.Discount,
                    i.Tax,
                    i.Total))
                    .ToList())
        });
    }

    [HttpPost("purchases")]
    public async Task<IActionResult> CreatePurchase(
        CreatePurchaseRequest r,
        CancellationToken ct)
    {
        return Ok(new
        {
            success = true,
            data = await service.CreatePurchaseAsync(r, UserId, ct)
        });
    }

    [HttpPost("purchases/{id:int}/approve")]
    [Authorize(Roles = "Admin,Manager,Procurement")]
    public async Task<IActionResult> Approve(
        int id,
        CancellationToken ct)
    {
        return await service.ApprovePurchaseAsync(id, ct) is { } x
            ? Ok(new
            {
                success = true,
                data = x
            })
            : NotFound();
    }

    [HttpPost("purchases/{id:int}/receive")]
    [Authorize(Roles = "Admin,Manager,Procurement,Inventory")]
    public async Task<IActionResult> Receive(
        int id,
        CancellationToken ct)
    {
        return await service.ReceivePurchaseAsync(id, UserId, ct) is { } x
            ? Ok(new
            {
                success = true,
                data = x
            })
            : NotFound();
    }

    [HttpPost("purchases/{id:int}/cancel")]
    [Authorize(Roles = "Admin,Manager,Procurement")]
    public async Task<IActionResult> CancelPurchase(
        int id,
        CancellationToken ct)
    {
        var x = await db.PurchaseOrders.FindAsync([id], ct);

        if (x is null)
            return NotFound();

        x.Status = BizERP.Domain.Enums.PurchaseOrderStatus.Cancelled;

        await db.SaveChangesAsync(ct);

        return NoContent();
    }
}
