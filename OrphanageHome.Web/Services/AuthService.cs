using OrphanageHome.Web.Models;

namespace OrphanageHome.Web.Services;

public class AuthService
{
    private readonly ApiClient _api;
    private readonly JwtAuthStateProvider _provider;

    public AuthService(ApiClient api, JwtAuthStateProvider provider)
    {
        _api = api;
        _provider = provider;
    }

    public async Task<ApiResult<LoginResponse>> LoginAsync(LoginModel model)
    {
        var result = await _api.PostAsync<LoginResponse>(
            "api/auth/login", new { model.Email, model.Password });

        if (result.Success && !string.IsNullOrEmpty(result.Data?.Token))
            await _provider.SignInAsync(result.Data.Token);

        return result;
    }

    public Task<ApiResult<Empty>> RegisterAsync(RegisterModel model) =>
        _api.PostAsync<Empty>("api/auth/register",
            new { model.Email, model.Password, model.FirstName, model.LastName });

    public Task LogoutAsync() => _provider.SignOutAsync();
}