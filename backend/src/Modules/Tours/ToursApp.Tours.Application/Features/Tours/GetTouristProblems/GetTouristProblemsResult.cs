namespace ToursApp.Tours.Application.Features.Tours.GetTouristProblems;

public class GetTouristProblemsResult
{
    public bool Success { get; set; }

    public List<TouristProblemModel> Problems { get; set; } = new();

    public static GetTouristProblemsResult Ok(List<TouristProblemModel> problems)
    {
        return new GetTouristProblemsResult
        {
            Success = true,
            Problems = problems
        };
    }
}

public class TouristProblemModel
{
    public long Id { get; set; }
    public long TourId { get; set; }
    public long TouristId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    public string TourName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}