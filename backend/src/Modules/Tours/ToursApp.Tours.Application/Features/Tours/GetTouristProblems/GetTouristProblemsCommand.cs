namespace ToursApp.Tours.Application.Features.Tours.GetTouristProblems;

public class GetTouristProblemsCommand
{
    public long TouristId { get; }

    public GetTouristProblemsCommand(long touristId)
    {
        TouristId = touristId;
    }
}