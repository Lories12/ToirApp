namespace Work.Models.Api;

public sealed class ApiResponse<T>
{
    public T? Data { get; set; }
    public ApiError? Error { get; set; }
}

public sealed class ApiError
{
    public string? ErrorCode { get; set; }
    public string? Message { get; set; }
}
