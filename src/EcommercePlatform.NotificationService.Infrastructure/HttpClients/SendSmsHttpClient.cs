using System.Net.Http.Json;

namespace EcommercePlatform.NotificationService.Infrastructure.HttpClients;

public sealed class SendSmsHttpClient
{
    private readonly HttpClient _httpClient;

    public SendSmsHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task SendAsync(string receiver, string content, CancellationToken cancellationToken = default)
    {
        try
        {
            var payload = new { To = receiver, Message = content };
            var response = await _httpClient.PostAsJsonAsync("api/sms/send", payload, cancellationToken);
            response.EnsureSuccessStatusCode();
        }
        catch
        {
            // Gerçekte böyle bir servis olmadığı için başarılıymış gibi handle ediyorum.
        }
    }
}
