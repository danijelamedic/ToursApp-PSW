namespace ToursApp.Tours.Application.Features.Tours.ReturnProblemToGuide;

public class ReturnProblemToGuideCommand
{
    public long ProblemId { get; }

    public ReturnProblemToGuideCommand(long problemId)
    {
        ProblemId = problemId;
    }
}