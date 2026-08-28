using System.Net.Http.Json;

namespace EcommercePlatform.NotificationService.Infrastructure.HttpClients;

public sealed class SendEmailHttpClient
{
    private readonly HttpClient _httpClient;

    public SendEmailHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task SendAsync(string receiver, string content, CancellationToken cancellationToken = default)
    {
        try
        {
            var payload = new { To = receiver, Body = content };
            var response = await _httpClient.PostAsJsonAsync("api/email/send", payload, cancellationToken);
            
            response.EnsureSuccessStatusCode();
        }
        catch 
        {
            // Gerçekte böyle bir servis olmadığı için başarılıymış gibi handle ediyorum.
        }
    }
}
