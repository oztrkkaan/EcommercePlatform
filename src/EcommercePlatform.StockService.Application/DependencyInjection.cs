using EcommercePlatform.StockService.Application.Behaviours;
using EcommercePlatform.StockService.Application.Features.Stock.DecreaseStock;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace EcommercePlatform.StockService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddStockApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        services.AddTransient<IPipelineBehavior<DecreaseStockCommand, DecreaseStockResult>, RequestResponseLoggingBehavior<DecreaseStockCommand, DecreaseStockResult>>();

        return services;
    }
}
