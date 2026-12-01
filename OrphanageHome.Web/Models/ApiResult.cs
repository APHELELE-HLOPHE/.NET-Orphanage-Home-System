namespace OrphanageHome.Web.Models;

public class Empty { }  

public class ApiResult<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? Error { get; init; }
}