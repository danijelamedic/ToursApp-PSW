using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToursApp.Users.Application.Features.Administration.UnblockUser;
using ToursApp.Users.Application.Interfaces;
using ToursApp.Users.Core.Domain.Users;
using ToursApp.Users.Core.Domain.Users.Enums;
using Xunit;

namespace ToursApp.Users.Tests.Features.Administration.UnblockUser
{
    public class UnblockUserHandlerTests
    {
        [Fact]
        public async Task Handle_Should_Unblock_User()
        {
            // Arrange
            var userRepositoryMock = new Mock<IUserRepository>();

            var user = new User(
                "user",
                "hash",
                "Test",
                "User",
                "email",
                UserRole.Tourist,
                new List<UserInterest>(),
                true
            );

            for (int i = 0; i < 5; i++)
                user.RecordFailedLogin();

            userRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(user);

            userRepositoryMock
                .Setup(x => x.UpdateAsync(user))
                .Returns(Task.CompletedTask);

            var handler = new UnblockUserHandler(userRepositoryMock.Object);

            // Act
            await handler.Handle(1);

            // Assert
            Assert.False(user.IsBlocked);
            userRepositoryMock.Verify(x => x.UpdateAsync(user), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_Throw_When_BlockCount_Is_3()
        {
            var userRepositoryMock = new Mock<IUserRepository>();

            var user = new User(
                "user",
                "hash",
                "Test",
                "User",
                "email",
                UserRole.Tourist,
                new List<UserInterest>(),
                true
            );

            // simulacija 3 blokiranja
            for (int cycle = 0; cycle < 3; cycle++)
            {
                for (int i = 0; i < 5; i++)
                    user.RecordFailedLogin();

                if (cycle < 2)
                    user.Unblock();
            }

            userRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(user);

            var handler = new UnblockUserHandler(userRepositoryMock.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(1));
        }
    }
}
