using Microsoft.Extensions.Logging;

namespace EcommercePlatform.NotificationService.Infrastructure.HttpClients;

public sealed class LoggingDelegatingHandler : DelegatingHandler
{
    private readonly ILogger<LoggingDelegatingHandler> _logger;

    public LoggingDelegatingHandler(ILogger<LoggingDelegatingHandler> logger)
    {
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Sending HTTP {Method} request to {Uri}",
            request.Method, request.RequestUri);

        if (request.Content is not null)
        {
            var requestBody = await request.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogDebug("Request body: {Body}", requestBody);
        }

        var response = await base.SendAsync(request, cancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        _logger.LogInformation(
            "Received HTTP {StatusCode} response from {Uri}",
            (int)response.StatusCode, request.RequestUri);

        return response;
    }
}
