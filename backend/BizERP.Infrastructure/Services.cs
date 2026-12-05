
using BizERP.Application.DTOs;
using BizERP.Application.Interfaces;
using BizERP.Domain.Entities;
using BizERP.Domain.Enums;
using BizERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BizERP.Infrastructure.Services;

public class TransactionService(BizErpDbContext db) : ITransactionService
{
    static SalesOrderDto SD(SalesOrder x) =>
        new(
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
                i.Total)).ToList());

    static PurchaseOrderDto PD(PurchaseOrder x) =>
        new(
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
                i.Total)).ToList());

    public async Task<SalesOrderDto> CreateSaleAsync(
        CreateSaleRequest r,
        int uid,
        CancellationToken ct)
    {
        if (r.Items.Count == 0)
            throw new InvalidOperationException("Sale must contain items.");

        if (!await db.Customers.AnyAsync(
            x => x.Id == r.CustomerId && x.IsActive,
            ct))
        {
            throw new KeyNotFoundException("Customer not found.");
        }

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var o = new SalesOrder
        {
            OrderNumber = "SO-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"),
            CustomerId = r.CustomerId,
            CreatedBy = uid
        };

        foreach (var i in r.Items)
        {
            var p = await db.Products.FindAsync([i.ProductId], ct)
                ?? throw new KeyNotFoundException("Product not found: " + i.ProductId);

            if (i.Quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            var disc = i.Discount < 0 ? 0 : i.Discount;
            var tax = i.Tax < 0 ? 0 : i.Tax;
            var unitPrice = p.SellingPrice;
            var sub = i.Quantity * unitPrice;
            var total = sub - disc + tax;

            o.Items.Add(new SalesOrderItem
            {
                ProductId = p.Id,
                Quantity = i.Quantity,
                UnitPrice = unitPrice,
                Discount = disc,
                Tax = tax,
                Total = total
            });

            o.SubTotal += sub;
            o.DiscountAmount += disc;
            o.TaxAmount += tax;
        }

        o.TotalAmount = o.SubTotal - o.DiscountAmount + o.TaxAmount;

        db.SalesOrders.Add(o);

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return await GetSale(o.Id, ct)!;
    }

    public async Task<SalesOrderDto?> ConfirmSaleAsync(
        int id,
        int uid,
        CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var o = await db.SalesOrders
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .Include(x => x.Customer)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (o is null)
            return null;

        if (o.Status != SalesOrderStatus.Draft)
            throw new InvalidOperationException("Only draft sales can be confirmed.");

        foreach (var i in o.Items)
        {
            var p = i.Product;

            if (p.QuantityInStock < i.Quantity)
                throw new InvalidOperationException($"Insufficient stock for {p.Name}.");

            p.QuantityInStock -= i.Quantity;
        }

        // Stock is updated below using the first warehouse.
        foreach (var i in o.Items)
        {
            var stock = await db.InventoryStocks
                .Where(s => s.ProductId == i.ProductId)
                .OrderBy(s => s.WarehouseId)
                .FirstOrDefaultAsync(ct);

            if (stock is null)
                throw new InvalidOperationException(
                    "No warehouse stock record for product " + i.ProductId);

            if (stock.Quantity - stock.ReservedQuantity < i.Quantity)
                throw new InvalidOperationException(
                    "Insufficient warehouse stock for " + i.Product.Name);

            stock.Quantity -= i.Quantity;

            db.InventoryTransactions.Add(new InventoryTransaction
            {
                ProductId = i.ProductId,
                WarehouseId = stock.WarehouseId,
                TransactionType = InventoryTransactionType.Sale,
                Quantity = i.Quantity,
                ReferenceType = "SalesOrder",
                ReferenceId = o.Id,
                CreatedBy = uid
            });
        }

        o.Status = SalesOrderStatus.Completed;
        o.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return SD(o);
    }

    public async Task<PurchaseOrderDto> CreatePurchaseAsync(
        CreatePurchaseRequest r,
        int uid,
        CancellationToken ct)
    {
        if (r.Items.Count == 0)
            throw new InvalidOperationException("Purchase must contain items.");

        var o = new PurchaseOrder
        {
            PurchaseOrderNumber = "PO-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"),
            SupplierId = r.SupplierId,
            ExpectedDate = r.ExpectedDate,
            CreatedBy = uid
        };

        foreach (var i in r.Items)
        {
            var p = await db.Products.FindAsync([i.ProductId], ct)
                ?? throw new KeyNotFoundException("Product not found.");

            var sub = i.Quantity * i.UnitCost;

            o.Items.Add(new PurchaseOrderItem
            {
                ProductId = p.Id,
                Quantity = i.Quantity,
                UnitCost = p.CostPrice,
                Discount = Math.Max(0, i.Discount),
                Tax = Math.Max(0, i.Tax),
                Total = sub - Math.Max(0, i.Discount) + Math.Max(0, i.Tax)
            });

            o.SubTotal += sub;
            o.DiscountAmount += Math.Max(0, i.Discount);
            o.TaxAmount += Math.Max(0, i.Tax);
        }

        o.TotalAmount = o.SubTotal - o.DiscountAmount + o.TaxAmount;

        db.PurchaseOrders.Add(o);

        await db.SaveChangesAsync(ct);

        return await GetPurchase(o.Id, ct)!;
    }

    public async Task<PurchaseOrderDto?> ApprovePurchaseAsync(
        int id,
        CancellationToken ct)
    {
        var o = await db.PurchaseOrders
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .Include(x => x.Supplier)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (o is null)
            return null;

        if (o.Status != PurchaseOrderStatus.Submitted &&
            o.Status != PurchaseOrderStatus.Draft)
        {
            throw new InvalidOperationException(
                "Purchase cannot be approved from its current status.");
        }

        o.Status = PurchaseOrderStatus.Approved;

        await db.SaveChangesAsync(ct);

        return PD(o);
    }

    public async Task<PurchaseOrderDto?> ReceivePurchaseAsync(
        int id,
        int uid,
        CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var o = await db.PurchaseOrders
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .Include(x => x.Supplier)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (o is null)
            return null;

        if (o.Status != PurchaseOrderStatus.Approved)
            throw new InvalidOperationException(
                "Only approved purchases can be received.");

        foreach (var i in o.Items)
        {
            var stock = await db.InventoryStocks
                .Where(s => s.ProductId == i.ProductId)
                .OrderBy(s => s.WarehouseId)
                .FirstOrDefaultAsync(ct);

            if (stock is null)
                throw new InvalidOperationException(
                    "No warehouse stock record for product " + i.ProductId);

            stock.Quantity += i.Quantity;
            i.Product.QuantityInStock += i.Quantity;

            db.InventoryTransactions.Add(new InventoryTransaction
            {
                ProductId = i.ProductId,
                WarehouseId = stock.WarehouseId,
                TransactionType = InventoryTransactionType.Purchase,
                Quantity = i.Quantity,
                ReferenceType = "PurchaseOrder",
                ReferenceId = o.Id,
                CreatedBy = uid
            });
        }

        o.Status = PurchaseOrderStatus.Received;

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return PD(o);
    }

    async Task<SalesOrderDto?> GetSale(
        int id,
        CancellationToken ct) =>
        SD(await db.SalesOrders
            .Include(x => x.Customer)
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .FirstAsync(x => x.Id == id, ct));

    async Task<PurchaseOrderDto?> GetPurchase(
        int id,
        CancellationToken ct) =>
        PD(await db.PurchaseOrders
            .Include(x => x.Supplier)
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .FirstAsync(x => x.Id == id, ct));
}
