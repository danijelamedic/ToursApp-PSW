using Moq;
using ToursApp.Users.Application.Features.Administration.GetBlockedUsers;
using ToursApp.Users.Application.Interfaces;
using ToursApp.Users.Core.Domain.Users;
using ToursApp.Users.Core.Domain.Users.Enums;
using Xunit;

namespace ToursApp.Users.Tests.Features.Administration.GetBlockedUsers;

public class GetBlockedUsersHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Blocked_Users()
    {
        // Arrange
        var userRepositoryMock = new Mock<IUserRepository>();

        var blockedUser = new User(
            "blocked",
            "hash",
            "Blocked",
            "User",
            "blocked@gmail.com",
            UserRole.Tourist,
            new List<UserInterest>(),
            true
        );

        for (int i = 0; i < 5; i++)
            blockedUser.RecordFailedLogin();

        userRepositoryMock
            .Setup(x => x.GetBlockedUsersAsync())
            .ReturnsAsync(new List<User> { blockedUser });

        // Act
        var handler = new GetBlockedUsersHandler(userRepositoryMock.Object);
        var result = await handler.Handle();

        // Assert
        Assert.Single(result);
        Assert.Equal("blocked", result[0].Username);
        Assert.Equal(UserRole.Tourist, result[0].Role);
        Assert.Equal(1, result[0].BlockCount);

        userRepositoryMock.Verify(x => x.GetBlockedUsersAsync(), Times.Once);
    }
}