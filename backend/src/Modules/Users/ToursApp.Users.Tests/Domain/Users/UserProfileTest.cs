using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToursApp.Users.Core.Domain.Users;
using ToursApp.Users.Core.Domain.Users.Enums;
using Xunit;

namespace ToursApp.Users.Tests.Domain.Users
{
    public class UserProfileTest
    {
        [Fact]
        public void UpdateProfile_ShouldReplaceInterestsAndUpdateRecommendations()
        {
            var user = new User(
                "tourist",
                "hash",
                "Pera",
                "Peric",
                "pera@test.com",
                UserRole.Tourist,
                new List<UserInterest>
                {
            new UserInterest(1, Interest.Nature)
                },
                true);

            user.UpdateProfile(
                new List<UserInterest>
                {
            new UserInterest(1, Interest.Food),
            new UserInterest(1, Interest.Art)
                },
                false);

            Assert.Equal(2, user.Interests.Count);
            Assert.Contains(user.Interests, i => i.Interest == Interest.Food);
            Assert.Contains(user.Interests, i => i.Interest == Interest.Art);
            Assert.False(user.WantsRecommendations);
        }
    }
}
