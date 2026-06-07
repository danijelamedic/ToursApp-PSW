namespace ToursApp.Tours.Application.Features.Tours.GetTourProblemStatusHistory;

public class GetTourProblemStatusHistoryResult
{
    public bool Success { get; set; }
    public List<TourProblemStatusHistoryModel> Events { get; set; } = new();

    public static GetTourProblemStatusHistoryResult Ok(
        List<TourProblemStatusHistoryModel> events)
    {
        return new GetTourProblemStatusHistoryResult
        {
            Success = true,
            Events = events
        };
    }
}

public class TourProblemStatusHistoryModel
{
    public long Id { get; set; }
    public long TourProblemId { get; set; }
    public string OldStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}