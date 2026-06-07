using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Core.Domain.Tours;

public class TourProblemStatusEvent
{
    public long Id { get; private set; }
    public long TourProblemId { get; private set; }
    public TourProblemStatus OldStatus { get; private set; }
    public TourProblemStatus NewStatus { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private TourProblemStatusEvent() { }

    public TourProblemStatusEvent(TourProblemStatus oldStatus, TourProblemStatus newStatus)
    {
        OldStatus = oldStatus;
        NewStatus = newStatus;
        CreatedAt = DateTime.UtcNow;
    }
}