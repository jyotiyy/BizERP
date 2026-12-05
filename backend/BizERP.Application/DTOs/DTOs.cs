
namespace BizERP.Application.DTOs;

public record LoginRequest(
    string Email,
    string Password);

public record LoginResponse(
    string Token,
    int UserId,
    string Name,
    string Role);

public record CurrentUserDto(
    int Id,
    string Name,
    string Email,
    string Role);

public record EmployeeDto(
    int Id,
    string EmployeeCode,
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? Department,
    string? Position,
    DateTime HireDate,
    decimal Salary,
    bool IsActive);

public record CustomerDto(
    int Id,
    string CustomerCode,
    string Name,
    string? Email,
    string? Phone,
    string? Address,
    string? City,
    string? State,
    string? Country,
    string? PostalCode,
    bool IsActive);

public record SupplierDto(
    int Id,
    string SupplierCode,
    string Name,
    string? Email,
    string? Phone,
    string? Address,
    string? City,
    string? State,
    string? Country,
    string? PostalCode,
    bool IsActive);

public record ProductDto(
    int Id,
    string SKU,
    string Name,
    string? Description,
    int CategoryId,
    string Category,
    decimal CostPrice,
    decimal SellingPrice,
    decimal QuantityInStock,
    decimal ReorderLevel,
    string Unit,
    bool IsActive);

public record CategoryDto(
    int Id,
    string Name,
    string? Description,
    bool IsActive);

public record WarehouseDto(
    int Id,
    string Code,
    string Name,
    string? Location,
    bool IsActive);

public record StockDto(
    int Id,
    int ProductId,
    string SKU,
    string Product,
    int WarehouseId,
    string Warehouse,
    decimal Quantity,
    decimal ReservedQuantity,
    decimal Available,
    decimal ReorderLevel,
    string Status);

public record InventoryTransactionDto(
    int Id,
    int ProductId,
    string Product,
    int WarehouseId,
    string Warehouse,
    string TransactionType,
    decimal Quantity,
    string? ReferenceType,
    int? ReferenceId,
    string? Notes,
    DateTime CreatedAt);

public record OrderItemRequest(
    int ProductId,
    decimal Quantity,
    decimal UnitPrice,
    decimal Discount,
    decimal Tax);

public record PurchaseItemRequest(
    int ProductId,
    decimal Quantity,
    decimal UnitCost,
    decimal Discount,
    decimal Tax);

public record CreateSaleRequest(
    int CustomerId,
    List<OrderItemRequest> Items);

public record CreatePurchaseRequest(
    int SupplierId,
    DateTime? ExpectedDate,
    List<PurchaseItemRequest> Items);

public record OrderItemDto(
    int ProductId,
    string SKU,
    string Product,
    decimal Quantity,
    decimal UnitPrice,
    decimal Discount,
    decimal Tax,
    decimal Total);

public record SalesOrderDto(
    int Id,
    string OrderNumber,
    int CustomerId,
    string Customer,
    DateTime OrderDate,
    string Status,
    decimal SubTotal,
    decimal TaxAmount,
    decimal DiscountAmount,
    decimal TotalAmount,
    List<OrderItemDto> Items);

public record PurchaseOrderDto(
    int Id,
    string PurchaseOrderNumber,
    int SupplierId,
    string Supplier,
    DateTime OrderDate,
    DateTime? ExpectedDate,
    string Status,
    decimal SubTotal,
    decimal TaxAmount,
    decimal DiscountAmount,
    decimal TotalAmount,
    List<OrderItemDto> Items);

public record AdjustStockRequest(
    int ProductId,
    int WarehouseId,
    decimal Quantity,
    string? Notes);

public record DashboardSummaryDto(
    decimal TotalSales,
    decimal TotalPurchases,
    int TotalCustomers,
    int TotalProducts,
    int TotalEmployees,
    decimal TotalInventoryValue,
    int LowStockProducts,
    int PendingPurchaseOrders,
    int PendingSalesOrders);
