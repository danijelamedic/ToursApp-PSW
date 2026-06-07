namespace ToursApp.Tours.Application.Features.Tours.GetTourProblemStatusHistory;

public class GetTourProblemStatusHistoryCommand
{
    public long ProblemId { get; }

    public GetTourProblemStatusHistoryCommand(long problemId)
    {
        ProblemId = problemId;
    }
}