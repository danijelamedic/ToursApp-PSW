namespace ToursApp.Tours.Application.Features.Tours.CreateTour;

public class CreateTourResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public long? TourId { get; set; }
    public static CreateTourResult Ok(long tourId)
    {
        return new CreateTourResult
        {
            Success = true,
            TourId = tourId
        };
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