using System.Net.Http.Json;

namespace EcommercePlatform.NotificationService.Infrastructure.HttpClients.NotificationService;

public sealed class NotificationServiceHttpClient
{
    private readonly HttpClient _httpClient;

    public NotificationServiceHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task SendAsync(
        int type,
        string content,
        string receiver,
        CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            Type = type,
            Content = content,
            Receiver = receiver
        };

        var response = await _httpClient.PostAsJsonAsync("api/notification/send", payload, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Notification API returned {response.StatusCode}");
        }
    }
}
