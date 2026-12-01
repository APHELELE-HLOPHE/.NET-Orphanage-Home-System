using OrphanageHome.Web.Models;

namespace OrphanageHome.Web.Services;

public class VisitService
{
    private readonly ApiClient _api;

    public VisitService(ApiClient api) => _api = api;

    public Task<ApiResult<Empty>> BookAsync(VisitCreateModel model) =>
        _api.PostAsync<Empty>("api/visit/book", new
        {
            VisitDate = model.VisitDate.ToUniversalTime(),
            model.Purpose,
            model.Notes
        });
    public Task<ApiResult<List<Visit>>> GetMineAsync() =>
        _api.GetAsync<List<Visit>>("api/visit/mine");

    public Task<ApiResult<List<Visit>>> GetAllAsync() =>
        _api.GetAsync<List<Visit>>("api/visit");

    public Task<ApiResult<StatusResponse>> SetStatusAsync(int id, string status) =>
        _api.PutAsync<StatusResponse>($"api/visit/approve/{id}", new { Status = status });
}