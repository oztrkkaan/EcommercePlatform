namespace EcommercePlatform.StockService.Consumer.Infrastructure.HttpClients;

public sealed class RetryDelegatingHandler : DelegatingHandler
{
    private const int MaxRetries = 3;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        HttpResponseMessage? response = null;

        for (int attempt = 1; attempt <= MaxRetries; attempt++)
        {
            try
            {
                response = await base.SendAsync(request, cancellationToken);

                if (response.IsSuccessStatusCode || (int)response.StatusCode < 500)
                    return response;
            }
            catch (HttpRequestException) when (attempt < MaxRetries)
            {
                // intentional: retry on transient network errors
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested && attempt < MaxRetries)
            {
                // intentional: retry on timeout (not on user-cancelled token)
            }

            if (attempt < MaxRetries)
            {
                var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)); // 1s, 2s
                await Task.Delay(delay, cancellationToken);
            }
        }

        return response!;
    }
}
