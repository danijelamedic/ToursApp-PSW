namespace ToursApp.Tours.Application.Features.Tours.AddKeyPoint;

public class AddKeyPointResult
{
    public bool Success { get; }
    public string? Error { get; }

    private AddKeyPointResult(bool success, string? error)
    {
        Success = success;
        Error = error;
    }

    public static AddKeyPointResult Ok() => new(true, null);
    public static AddKeyPointResult Fail(string error) => new(false, error);
}