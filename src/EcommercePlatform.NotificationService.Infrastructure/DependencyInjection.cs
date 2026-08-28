using EcommercePlatform.NotificationService.Application.Abstractions;
using EcommercePlatform.NotificationService.Application.Abstractions.Repositories;
using EcommercePlatform.NotificationService.Infrastructure.HttpClients;
using EcommercePlatform.NotificationService.Infrastructure.Notifications;
using EcommercePlatform.NotificationService.Infrastructure.Persistence;
using EcommercePlatform.NotificationService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EcommercePlatform.NotificationService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<NotificationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("NotificationDb"),
                npgsql => npgsql.MigrationsAssembly(typeof(NotificationDbContext).Assembly.FullName)));

        services.AddScoped<INotificationHistoryRepository, NotificationHistoryRepository>();

        services.AddTransient<LoggingDelegatingHandler>();

        services.AddHttpClient<SendSmsHttpClient>(client =>
        {
            client.BaseAddress = new Uri(
                configuration["HttpClients:SendSmsApi:BaseUrl"]!);
        }).AddHttpMessageHandler<LoggingDelegatingHandler>();

        services.AddHttpClient<SendEmailHttpClient>(client =>
        {
            client.BaseAddress = new Uri(
                configuration["HttpClients:SendEmailApi:BaseUrl"]!);
        }).AddHttpMessageHandler<LoggingDelegatingHandler>();

        services.AddScoped<SendSmsNotificationSender>();
        services.AddScoped<SendEmailNotificationSender>();
        services.AddScoped<ISendNotificationSenderFactory, SendNotificationSenderFactory>();

        return services;
    }
}
