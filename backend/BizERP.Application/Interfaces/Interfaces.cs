
using BizERP.Application.DTOs;

namespace BizERP.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken ct);

    Task<CurrentUserDto?> MeAsync(
        int userId,
        CancellationToken ct);
}

public interface ICrudService
{
    Task<object> ListAsync(
        string entity,
        string? search,
        int page,
        int pageSize,
        CancellationToken ct);

    Task<object?> GetAsync(
        string entity,
        int id,
        CancellationToken ct);

    Task<int> CreateAsync(
        string entity,
        object dto,
        CancellationToken ct);

    Task<bool> UpdateAsync(
        string entity,
        int id,
        object dto,
        CancellationToken ct);

    Task<bool> DeleteAsync(
        string entity,
        int id,
        CancellationToken ct);
}

public interface ITransactionService
{
    Task<SalesOrderDto> CreateSaleAsync(
        CreateSaleRequest request,
        int userId,
        CancellationToken ct);

    Task<SalesOrderDto?> ConfirmSaleAsync(
        int id,
        int userId,
        CancellationToken ct);

    Task<PurchaseOrderDto> CreatePurchaseAsync(
        CreatePurchaseRequest request,
        int userId,
        CancellationToken ct);

    Task<PurchaseOrderDto?> ApprovePurchaseAsync(
        int id,
        CancellationToken ct);

    Task<PurchaseOrderDto?> ReceivePurchaseAsync(
        int id,
        int userId,
        CancellationToken ct);
}

public interface IDashboardService
{
    Task<DashboardSummaryDto> SummaryAsync(
        CancellationToken ct);

    Task<object> SalesChartAsync(
        CancellationToken ct);

    Task<object> PurchaseChartAsync(
        CancellationToken ct);

    Task<object> TopProductsAsync(
        CancellationToken ct);
}
