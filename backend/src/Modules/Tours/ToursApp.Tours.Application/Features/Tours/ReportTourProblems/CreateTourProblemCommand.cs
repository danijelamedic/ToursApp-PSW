namespace ToursApp.Tours.Application.Features.ReportTourProblems;

public class CreateTourProblemCommand
{
    public long TourId { get; }
    public long TouristId { get; }

    public string Title { get; }
    public string Description { get; }

    public CreateTourProblemCommand(
        long tourId,
        long touristId,
        string title,
        string description)
    {
        TourId = tourId;
        TouristId = touristId;
        Title = title;
        Description = description;
    }
}