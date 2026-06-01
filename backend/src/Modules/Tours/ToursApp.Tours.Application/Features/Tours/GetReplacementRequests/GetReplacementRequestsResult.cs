namespace ToursApp.Tours.Application.Features.Tours.GetReplacementRequests;

public class GetReplacementRequestsResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public List<ReplacementRequestModel> Requests { get; set; } = new();

    public static GetReplacementRequestsResult Ok(List<ReplacementRequestModel> requests)
    {
        return new GetReplacementRequestsResult
        {
            Success = true,
            Requests = requests
        };
    }

    public static GetReplacementRequestsResult Fail(string error)
    {
        return new GetReplacementRequestsResult
        {
            Success = false,
            Error = error
        };
    }
}

public class ReplacementRequestModel
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal Price { get; set; }
    public long GuideId { get; set; }
}