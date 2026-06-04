using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Core.Domain.Tours;

public class TourProblemStatusEvent
{
    public long Id { get; private set; }
    public long TourProblemId { get; private set; }
    public TourProblemStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private TourProblemStatusEvent() { }

    public TourProblemStatusEvent(TourProblemStatus status)
    {
        Status = status;
        CreatedAt = DateTime.UtcNow;
    }
}