namespace ToursApp.Tours.Application.Features.Tours.GetGuideTourProblems;

public class GetGuideTourProblemsCommand
{
    public long GuideId { get; }

    public GetGuideTourProblemsCommand(long guideId)
    {
        GuideId = guideId;
    }
}