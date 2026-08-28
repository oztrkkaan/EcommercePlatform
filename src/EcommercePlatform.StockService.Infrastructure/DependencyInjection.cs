using EcommercePlatform.StockService.Domain.Interfaces.Repositories;
using EcommercePlatform.StockService.Infrastructure.Persistence;
using EcommercePlatform.StockService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EcommercePlatform.StockService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddStockInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<StockDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("StockDb"),
                npgsql => npgsql.MigrationsAssembly(typeof(StockDbContext).Assembly.FullName)));

        services.AddScoped<IStockRepository, StockRepository>();
        services.AddScoped<IStockTransactionRepository, StockTransactionRepository>();

        return services;
    }
}
