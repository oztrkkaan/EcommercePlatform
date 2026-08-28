using EcommercePlatform.StockService.Consumer.Consumers;
using EcommercePlatform.StockService.Consumer.Infrastructure.HttpClients;
using EcommercePlatform.StockService.Consumer.Infrastructure.HttpClients.StockService;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddTransient<RetryDelegatingHandler>();

builder.Services.AddHttpClient<StockServiceHttpClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["StockServiceApi:BaseUrl"]);
})
.AddHttpMessageHandler<RetryDelegatingHandler>();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<StockDecreaseRequestedConsumer>();

    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMQ:Host"] ?? "rabbitmq://localhost", h =>
        {
            h.Username(builder.Configuration["RabbitMQ:Username"] ?? "guest");
            h.Password(builder.Configuration["RabbitMQ:Password"] ?? "guest");
        });

        cfg.ReceiveEndpoint("stock-decrease-requested-queue", e =>
        {
            e.Durable = true;
            e.ConfigureConsumer<StockDecreaseRequestedConsumer>(ctx);
            e.Bind<EcommercePlatform.Contracts.Events.StockDecreaseRequestedEvent>();
        });
    });
});

IHost host = builder.Build();
host.Run();

