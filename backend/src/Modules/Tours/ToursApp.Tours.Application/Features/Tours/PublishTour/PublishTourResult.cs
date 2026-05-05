namespace ToursApp.Tours.Application.Features.Tours.PublishTour;

public class PublishTourResult
{
    public bool Success { get; }
    public string? Error { get; }

    private PublishTourResult(bool success, string? error)
    {
        Success = success;
        Error = error;
    }

    public static PublishTourResult Ok() => new(true, null);
    public static PublishTourResult Fail(string error) => new(false, error);
}