namespace ToursApp.Tours.Application.Features.Tours.SendTourProblemToReview;

public class SendTourProblemToReviewCommand
{
    public long ProblemId { get; }
    public long GuideId { get; }

    public SendTourProblemToReviewCommand(long problemId, long guideId)
    {
        ProblemId = problemId;
        GuideId = guideId;
    }
}