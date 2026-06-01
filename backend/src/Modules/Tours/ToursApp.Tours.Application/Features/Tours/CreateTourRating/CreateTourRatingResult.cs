namespace ToursApp.Tours.Application.Features.Tours.CreateTourRating;

public class CreateTourRatingResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }

    public static CreateTourRatingResult Ok()
    {
        return new CreateTourRatingResult
        {
            Success = true
        };
    }

    public static CreateTourRatingResult Fail(string error)
    {
        return new CreateTourRatingResult
        {
            Success = false,
            Error = error
        };
    }
}