namespace ToursApp.Tours.Application.Features.Tours.GetProblemsInReview;

public class GetProblemsInReviewResult
{
    public bool Success { get; set; }
    public List<ProblemInReviewModel> Problems { get; set; } = new();

    public static GetProblemsInReviewResult Ok(List<ProblemInReviewModel> problems)
    {
        return new GetProblemsInReviewResult
        {
            Success = true,
            Problems = problems
        };
    }
}

public class ProblemInReviewModel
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