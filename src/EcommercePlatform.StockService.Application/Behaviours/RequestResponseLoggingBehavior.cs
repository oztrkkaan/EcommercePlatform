using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EcommercePlatform.StockService.Application.Behaviours;

public sealed class RequestResponseLoggingBehavior<TRequest, TResponse>
                    : IPipelineBehavior<TRequest, TResponse>
                    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<RequestResponseLoggingBehavior<TRequest, TResponse>> _logger;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = false
    };

    public RequestResponseLoggingBehavior(ILogger<RequestResponseLoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var requestJson = JsonSerializer.Serialize(request, _jsonOptions);

        _logger.LogInformation("[Pipeline] {RequestName} received. Payload: {Request}", requestName, requestJson);

        var response = await next(cancellationToken);

        var responseJson = JsonSerializer.Serialize(response, _jsonOptions);

        _logger.LogInformation("[Pipeline] {RequestName} completed. Response: {Response}", requestName, responseJson);

        return response;
    }
}
