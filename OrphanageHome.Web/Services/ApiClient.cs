using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using OrphanageHome.Web.Models;

namespace OrphanageHome.Web.Services;

public class ApiClient
{
    private readonly IHttpClientFactory _factory;
    private readonly JwtAuthStateProvider _auth;

    public ApiClient(IHttpClientFactory factory, JwtAuthStateProvider auth)
    {
        _factory = factory;
        _auth = auth;
    }

    public Task<ApiResult<T>> GetAsync<T>(string url) => SendAsync<T>(HttpMethod.Get, url, null);
    public Task<ApiResult<T>> PostAsync<T>(string url, object body) => SendAsync<T>(HttpMethod.Post, url, body);
    public Task<ApiResult<T>> PutAsync<T>(string url, object? body = null) => SendAsync<T>(HttpMethod.Put, url, body);

    private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string url, object? body)
    {
        try
        {
            await _auth.GetAuthenticationStateAsync(); 
            var hadToken = !string.IsNullOrEmpty(_auth.Token);

            using var request = new HttpRequestMessage(method, url);
            if (hadToken)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _auth.Token);
            if (body is not null)
                request.Content = JsonContent.Create(body);

            var client = _factory.CreateClient("Api");
            using var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                T? data = default;
                if (typeof(T) != typeof(Empty))
                    data = await response.Content.ReadFromJsonAsync<T>();

                return new ApiResult<T> { Success = true, Data = data };
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized && hadToken)
            {
                await _auth.SignOutAsync();
                return Fail<T>("Your session has expired. Please log in again.");
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
                return Fail<T>("You do not have permission to do that.");

            return Fail<T>(await ReadError(response));
        }
        catch (HttpRequestException)
        {
            return Fail<T>("Could not reach the server. Please try again later.");
        }
    }

    private static ApiResult<T> Fail<T>(string error) =>
        new() { Success = false, Error = error };
    private static async Task<string> ReadError(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(text))
            return $"Request failed ({(int)response.StatusCode}).";

        try
        {
            using var doc = JsonDocument.Parse(text);
            if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                doc.RootElement.TryGetProperty("message", out var msg))
                return msg.GetString() ?? text;
        }
        catch (JsonException) {}

        return text.Trim('"');
    }
}