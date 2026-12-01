using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace OrphanageHome.Web.Services;

public class JwtAuthStateProvider : AuthenticationStateProvider
{
    private const string TokenKey = "authToken";
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    private readonly ProtectedLocalStorage _storage;
    private string? _token;
    private bool _loaded;

    public JwtAuthStateProvider(ProtectedLocalStorage storage) => _storage = storage;

    public string? Token => _token;

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!_loaded)
        {
            try
            {
                var result = await _storage.GetAsync<string>(TokenKey);
                _token = result.Success ? result.Value : null;
            }
            catch
            {
                _token = null;
            }
            _loaded = true;
        }

        var principal = BuildPrincipal(_token);
        if (principal == Anonymous) _token = null;

        return new AuthenticationState(principal);
    }

    public async Task SignInAsync(string token)
    {
        _token = token;
        _loaded = true;
        await _storage.SetAsync(TokenKey, token);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task SignOutAsync()
    {
        _token = null;
        _loaded = true;
        await _storage.DeleteAsync(TokenKey);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(Anonymous)));
    }
    private static ClaimsPrincipal BuildPrincipal(string? token)
    {
        if (string.IsNullOrWhiteSpace(token)) return Anonymous;

        try
        {
            var parts = token.Split('.');
            if (parts.Length < 2) return Anonymous;

            var json = Encoding.UTF8.GetString(Base64UrlDecode(parts[1]));
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("exp", out var exp) && exp.TryGetInt64(out var seconds) &&
                DateTimeOffset.FromUnixTimeSeconds(seconds) < DateTimeOffset.UtcNow)
                return Anonymous;

            var claims = new List<Claim>();
            foreach (var prop in root.EnumerateObject())
            {
               var values = prop.Value.ValueKind == JsonValueKind.Array
                    ? prop.Value.EnumerateArray().Select(v => v.ToString())
                    : new[] { prop.Value.ToString() };

                var name = prop.Name.ToLowerInvariant();
                var type =
                    name is "role" or "roles" || name.EndsWith("/role") ? ClaimTypes.Role :
                    name is "email" || name.EndsWith("/emailaddress") ? ClaimTypes.Email :
                    name is "nameid" || name.EndsWith("/nameidentifier") ? ClaimTypes.NameIdentifier :
                    name is "given_name" || name.EndsWith("/givenname") ? ClaimTypes.GivenName :
                    prop.Name;

                foreach (var value in values)
                    claims.Add(new Claim(type, value));
            }

            var identity = new ClaimsIdentity(claims, "jwt", ClaimTypes.Email, ClaimTypes.Role);
            return new ClaimsPrincipal(identity);
        }
        catch
        {
            return Anonymous;
        }
    }

    private static byte[] Base64UrlDecode(string input)
    {
        var s = input.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "="; break;
        }
        return Convert.FromBase64String(s);
    }
}