namespace ToursApp.Tours.Application.Features.Tours.TakeReplacement;

public class TakeReplacementResult
{
    public bool Success { get; }
    public string? ErrorMessage { get; }

    private TakeReplacementResult(bool success, string? errorMessage)
    {
        Success = success;
        ErrorMessage = errorMessage;
    }

    public static TakeReplacementResult Ok()
    {
        return new TakeReplacementResult(true, null);
    }

    public static TakeReplacementResult Fail(string errorMessage)
    {
        return new TakeReplacementResult(false, errorMessage);
    }
}