using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToursApp.Tours.Application.Interfaces
{
    public interface ITourRecommendationService
    {
        Task SendRecommendationsAsync(long tourId);
    }
}
