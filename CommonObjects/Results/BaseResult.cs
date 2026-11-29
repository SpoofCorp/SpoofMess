namespace CommonObjects.Results;

public interface IBaseResult
{
    public bool Success { get; }
    public string? Message { get; init; }
    public int StatusCode { get; }
}