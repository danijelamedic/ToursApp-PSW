using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToursApp.Tours.Core.Domain.Tours.Enums
{
    public enum TourStatus
    {
        Draft = 0,
        Published = 1,
        ReplacementRequested = 2,
        Cancelled = 3
    }
}
