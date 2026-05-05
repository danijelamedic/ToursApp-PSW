namespace ToursApp.Tours.Application.Features.Tours.CreateTour;

public class CreateTourResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }

    public static CreateTourResult Ok()
    {
        return new CreateTourResult { Success = true };
    }

    public static CreateTourResult Fail(string error)
    {
        return new CreateTourResult
        {
            Success = false,
            Error = error
        };
    }
}