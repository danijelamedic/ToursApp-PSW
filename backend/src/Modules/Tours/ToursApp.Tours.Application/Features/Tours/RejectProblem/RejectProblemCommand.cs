namespace ToursApp.Tours.Application.Features.Tours.RejectProblem;

public class RejectProblemCommand
{
    public long ProblemId { get; }

    public RejectProblemCommand(long problemId)
    {
        ProblemId = problemId;
    }
}