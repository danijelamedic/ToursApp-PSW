using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToursApp.Users.Application.Features.Authentication.Login;
using ToursApp.Users.Application.Interfaces;
using ToursApp.Users.Core.Domain.Users;
using ToursApp.Users.Core.Domain.Users.Enums;
using Xunit;

namespace ToursApp.Users.Tests.Features.Authentication.Login
{
    public class LoginHandlerTests
    {
        [Fact]
        public async Task Handle_Should_Login_User_When_Data_Is_Valid()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();

            var user = new User(
                "testuser",
                "hashedPassword",
                "Test",
                "User",
                "test@gmail.com",
                UserRole.Tourist,
                new List<UserInterest>(),
                true
            );

            userRepositoryMock
                .Setup(x => x.GetByUsernameAsync("testuser"))
                .ReturnsAsync(user);

            passwordHasherMock
                .Setup(x => x.Verify("123456", "hashedPassword"))
                .Returns(true);

            var command = new LoginCommand
            {
                Username = "testuser",
                Password = "123456"
            };

            var handler = new LoginHandler(
                userRepositoryMock.Object,
                passwordHasherMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.True(result.Success);
            Assert.Null(result.Error);
        }

        [Fact]
        public async Task Handle_Should_Fail_When_Password_Is_Incorrect()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();

            var user = new User(
                "testuser",
                "hashedPassword",
                "Test",
                "User",
                "test@gmail.com",
                UserRole.Tourist,
                new List<UserInterest>(),
                true
            );

            userRepositoryMock
                .Setup(x => x.GetByUsernameAsync("testuser"))
                .ReturnsAsync(user);

            passwordHasherMock
                .Setup(x => x.Verify("wrongPassword", "hashedPassword"))
                .Returns(false);

            var command = new LoginCommand
            {
                Username = "testuser",
                Password = "wrongPassword"
            };

            var handler = new LoginHandler(
                userRepositoryMock.Object,
                passwordHasherMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid username or password", result.Error);
        }

        [Fact]
        public async Task Handle_Should_Fail_When_User_Does_Not_Exist()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();

            userRepositoryMock
                .Setup(x => x.GetByUsernameAsync("unknownUser"))
                .ReturnsAsync((User?)null);

            var command = new LoginCommand
            {
                Username = "unknownUser",
                Password = "123456"
            };

            var handler = new LoginHandler(
                userRepositoryMock.Object,
                passwordHasherMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid username or password", result.Error);
        }

        [Fact]
        public async Task Handle_Should_Fail_When_Username_Is_Empty()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();

            var command = new LoginCommand
            {
                Username = "",
                Password = "123456"
            };

            var handler = new LoginHandler(
                userRepositoryMock.Object,
                passwordHasherMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Username is required", result.Error);

            userRepositoryMock.Verify(x => x.GetByUsernameAsync(It.IsAny<string>()), Times.Never);
            passwordHasherMock.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_Fail_When_Password_Is_Empty()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();

            var command = new LoginCommand
            {
                Username = "testuser",
                Password = ""
            };

            var handler = new LoginHandler(
                userRepositoryMock.Object,
                passwordHasherMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Password is required", result.Error);

            userRepositoryMock.Verify(x => x.GetByUsernameAsync(It.IsAny<string>()), Times.Never);
            passwordHasherMock.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_Not_Verify_Password_When_User_Does_Not_Exist()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();

            userRepositoryMock
                .Setup(x => x.GetByUsernameAsync("unknownUser"))
                .ReturnsAsync((User?)null);

            var command = new LoginCommand
            {
                Username = "unknownUser",
                Password = "123456"
            };

            var handler = new LoginHandler(
                userRepositoryMock.Object,
                passwordHasherMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid username or password", result.Error);

            passwordHasherMock.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }
    }
}
