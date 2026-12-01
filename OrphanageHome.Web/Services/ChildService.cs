using OrphanageHome.Web.Models;

namespace OrphanageHome.Web.Services;

public class ChildService
{
    private readonly ApiClient _api;

    public ChildService(ApiClient api) => _api = api;

    public Task<ApiResult<List<Child>>> GetAllAsync() =>
        _api.GetAsync<List<Child>>("api/children");

    public Task<ApiResult<Child>> CreateAsync(ChildCreateModel model) =>
        _api.PostAsync<Child>("api/children/child", model);

    public Task<ApiResult<Empty>> ArchiveAsync(int id) =>
        _api.PutAsync<Empty>($"api/children/delete/{id}");
}