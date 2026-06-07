namespace ToursApp.Tours.Application.Features.Tours.ResolveTourProblems
{
    public class ResolveTourProblemCommand
    {
        public long ProblemId { get; }
        public long GuideId { get; }

        public ResolveTourProblemCommand(
            long problemId,
            long guideId)
        {
            ProblemId = problemId;
            GuideId = guideId;
        }
    }
}
