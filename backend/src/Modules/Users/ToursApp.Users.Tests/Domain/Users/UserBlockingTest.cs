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
    public class UserBlockingTest
    {

        [Fact]
        public void Should_Block_User_After_5_Failed_Logins()
        {
            var user = new User("u", "p", "n", "l", "e", UserRole.Tourist, new List<UserInterest>(), false);

            for (int i = 0; i < 5; i++)
                user.RecordFailedLogin();

            Assert.True(user.IsBlocked);
            Assert.Equal(1, user.BlockCount);
        }

        [Fact]
        public void Should_Unblock_User_If_BlockCount_Less_Than_3()
        {
            var user = new User("u", "p", "n", "l", "e", UserRole.Tourist, new List<UserInterest>(), false);

            for (int i = 0; i < 5; i++)
                user.RecordFailedLogin();

            user.Unblock();

            Assert.False(user.IsBlocked);
        }

        [Fact]
        public void Should_Not_Unblock_User_If_BlockCount_Is_3()
        {
            var user = new User(
                "u",
                "p",
                "n",
                "l",
                "e",
                UserRole.Tourist,
                new List<UserInterest>(),
                false
            );

            for (int blockCycle = 0; blockCycle < 3; blockCycle++)
            {
                for (int i = 0; i < 5; i++)
                    user.RecordFailedLogin();

                if (blockCycle < 2)
                    user.Unblock();
            }

            Assert.True(user.IsBlocked);
            Assert.Equal(3, user.BlockCount);
            Assert.Throws<InvalidOperationException>(() => user.Unblock());
        }
    }
}
