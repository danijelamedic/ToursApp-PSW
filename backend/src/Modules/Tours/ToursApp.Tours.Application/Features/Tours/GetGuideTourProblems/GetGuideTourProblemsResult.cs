namespace ToursApp.Tours.Application.Features.Tours.GetGuideTourProblems;

public class GetGuideTourProblemsResult
{
    public bool Success { get; set; }
    public List<GuideTourProblemModel> Problems { get; set; } = new();

    public static GetGuideTourProblemsResult Ok(List<GuideTourProblemModel> problems)
    {
        return new GetGuideTourProblemsResult
        {
            Success = true,
            Problems = problems
        };
    }
}

public class GuideTourProblemModel
{
    public long Id { get; set; }
    public long TourId { get; set; }
    public long TouristId { get; set; }
    public string TourName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}