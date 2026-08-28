using EcommercePlatform.NotificationService.Consumer.Consumers;
using EcommercePlatform.NotificationService.Infrastructure.HttpClients.NotificationService;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHttpClient<NotificationServiceHttpClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["NotificationServiceApi:BaseUrl"] ?? "http://localhost:5002/");
});

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<SendNotificationConsumer>();

    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMQ:Host"] ?? "rabbitmq://localhost", h =>
        {
            h.Username(builder.Configuration["RabbitMQ:Username"] ?? "guest");
            h.Password(builder.Configuration["RabbitMQ:Password"] ?? "guest");
        });

        cfg.ConfigureEndpoints(ctx);
    });
});

IHost host = builder.Build();
host.Run();

