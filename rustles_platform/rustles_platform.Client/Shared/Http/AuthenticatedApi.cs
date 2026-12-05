using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Forms;

namespace rustles_platform.Client.Shared.Http;

public sealed class AuthenticatedApi(HttpClient http, AntiforgeryStateProvider antiforgery)
{
    public async Task<HttpResponseMessage> PostAsync<T>(string path, T body, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path);
        var token = antiforgery.GetAntiforgeryToken();
        if (!string.IsNullOrWhiteSpace(token?.Value))
            request.Headers.Add("RequestVerificationToken", token.Value);
        request.Content = JsonContent.Create(body);
        // Caller owns the response; requests always include the current token.
        return await http.SendAsync(request, cancellationToken);
    }
}
