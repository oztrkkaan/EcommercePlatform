using EcommercePlatform.StockService.Consumer.Infrastructure.HttpClients.StockService.Models;
using System.Net;
using System.Net.Http.Json;

namespace EcommercePlatform.StockService.Consumer.Infrastructure.HttpClients.StockService;

public sealed class StockServiceHttpClient
{
    private readonly HttpClient _httpClient;

    public StockServiceHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<StockDecreaseHttpResult> DecreaseStockAsync(
        Guid orderItemId,
        Guid idempotencyKey,
        Guid productId,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        var body = new DecreaseStockHtttpRequest(orderItemId, idempotencyKey, productId, quantity);

        var response = await _httpClient.PutAsJsonAsync(
            "api/stock/decrease",
            body,
            cancellationToken);

        if (response.IsSuccessStatusCode)
            return new StockDecreaseHttpResult("Success", null);

        if (response.StatusCode == HttpStatusCode.UnprocessableEntity)
        {
            var content = await response.Content.ReadFromJsonAsync<StockDecreaseHttpResult>(
                cancellationToken: cancellationToken);
            
            return content!;
        }

        response.EnsureSuccessStatusCode();

        return new StockDecreaseHttpResult("TechnicalError", "Unexpected response");
    }
}






