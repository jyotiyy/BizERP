
using Microsoft.Extensions.Configuration;
using BizERP.Application.Interfaces;
using BizERP.Application.Services;
using BizERP.Infrastructure.Services;
using BizERP.Infrastructure.Authentication;
using BizERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BizERP.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection s,
        IConfiguration c)
    {
        s.AddDbContext<BizErpDbContext>(
            o => o.UseSqlServer(
                c.GetConnectionString("DefaultConnection")));

        s.AddScoped<IAuthService, JwtService>();

        s.AddScoped<ITransactionService, TransactionService>();

        return s;
    }
}
