namespace ToursApp.Tours.Application.Features.Tours.RequestReplacement;

public class RequestReplacementResult
{
    public bool Success { get; }
    public string? ErrorMessage { get; }

    private RequestReplacementResult(bool success, string? errorMessage)
    {
        Success = success;
        ErrorMessage = errorMessage;
    }

    public static RequestReplacementResult Ok()
    {
        return new RequestReplacementResult(true, null);
    }

    public static RequestReplacementResult Fail(string errorMessage)
    {
        return new RequestReplacementResult(false, errorMessage);
    }
}