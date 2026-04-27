using Moq;
using System.Collections.Generic;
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
            var jwtGeneratorMock = new Mock<IJwtGenerator>();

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

            userRepositoryMock
                .Setup(x => x.UpdateAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

            passwordHasherMock
                .Setup(x => x.Verify("123456", "hashedPassword"))
                .Returns(true);

            jwtGeneratorMock
                .Setup(x => x.GenerateToken(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns("fake-jwt-token");

            var command = new LoginCommand
            {
                Username = "testuser",
                Password = "123456"
            };

            var handler = new LoginHandler(
                userRepositoryMock.Object,
                passwordHasherMock.Object,
                jwtGeneratorMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.True(result.Success);
            Assert.Null(result.Error);
            Assert.Equal("fake-jwt-token", result.Token);
            Assert.Equal(UserRole.Tourist, result.Role);

            userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Once);
            jwtGeneratorMock.Verify(x => x.GenerateToken(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_Fail_When_Password_Is_Incorrect()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();
            var jwtGeneratorMock = new Mock<IJwtGenerator>();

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

            userRepositoryMock
                .Setup(x => x.UpdateAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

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
                passwordHasherMock.Object,
                jwtGeneratorMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid username or password", result.Error);
            Assert.Null(result.Token);

            userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Once);
            jwtGeneratorMock.Verify(x => x.GenerateToken(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_Fail_When_User_Does_Not_Exist()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();
            var jwtGeneratorMock = new Mock<IJwtGenerator>();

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
                passwordHasherMock.Object,
                jwtGeneratorMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid username or password", result.Error);

            passwordHasherMock.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
            jwtGeneratorMock.Verify(x => x.GenerateToken(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_Fail_When_Username_Is_Empty()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();
            var jwtGeneratorMock = new Mock<IJwtGenerator>();

            var command = new LoginCommand
            {
                Username = "",
                Password = "123456"
            };

            var handler = new LoginHandler(
                userRepositoryMock.Object,
                passwordHasherMock.Object,
                jwtGeneratorMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Username is required", result.Error);

            userRepositoryMock.Verify(x => x.GetByUsernameAsync(It.IsAny<string>()), Times.Never);
            passwordHasherMock.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
            jwtGeneratorMock.Verify(x => x.GenerateToken(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_Fail_When_Password_Is_Empty()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();
            var jwtGeneratorMock = new Mock<IJwtGenerator>();

            var command = new LoginCommand
            {
                Username = "testuser",
                Password = ""
            };

            var handler = new LoginHandler(
                userRepositoryMock.Object,
                passwordHasherMock.Object,
                jwtGeneratorMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Password is required", result.Error);

            userRepositoryMock.Verify(x => x.GetByUsernameAsync(It.IsAny<string>()), Times.Never);
            passwordHasherMock.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
            jwtGeneratorMock.Verify(x => x.GenerateToken(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_Not_Verify_Password_When_User_Does_Not_Exist()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();
            var jwtGeneratorMock = new Mock<IJwtGenerator>();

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
                passwordHasherMock.Object,
                jwtGeneratorMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid username or password", result.Error);

            passwordHasherMock.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
            jwtGeneratorMock.Verify(x => x.GenerateToken(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_Fail_When_User_Is_Blocked()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();
            var jwtGeneratorMock = new Mock<IJwtGenerator>();

            var user = new User(
                "blockeduser",
                "hashedPassword",
                "Blocked",
                "User",
                "blocked@gmail.com",
                UserRole.Tourist,
                new List<UserInterest>(),
                true
            );

            for (int i = 0; i < 5; i++)
            {
                user.RecordFailedLogin();
            }

            userRepositoryMock
                .Setup(x => x.GetByUsernameAsync("blockeduser"))
                .ReturnsAsync(user);

            var command = new LoginCommand
            {
                Username = "blockeduser",
                Password = "123456"
            };

            var handler = new LoginHandler(
                userRepositoryMock.Object,
                passwordHasherMock.Object,
                jwtGeneratorMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("User is blocked", result.Error);

            passwordHasherMock.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
            jwtGeneratorMock.Verify(x => x.GenerateToken(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Should_Increase_Failed_Login_Attempts_When_Password_Is_Incorrect()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();
            var jwtGeneratorMock = new Mock<IJwtGenerator>();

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

            userRepositoryMock
                .Setup(x => x.UpdateAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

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
                passwordHasherMock.Object,
                jwtGeneratorMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Invalid username or password", result.Error);
            Assert.Equal(1, user.FailedLoginAttempts);
            Assert.False(user.IsBlocked);

            userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_Block_User_After_Five_Failed_Attempts()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();
            var jwtGeneratorMock = new Mock<IJwtGenerator>();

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

            for (int i = 0; i < 4; i++)
            {
                user.RecordFailedLogin();
            }

            userRepositoryMock
                .Setup(x => x.GetByUsernameAsync("testuser"))
                .ReturnsAsync(user);

            userRepositoryMock
                .Setup(x => x.UpdateAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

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
                passwordHasherMock.Object,
                jwtGeneratorMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("User is blocked", result.Error);
            Assert.True(user.IsBlocked);
            Assert.Equal(0, user.FailedLoginAttempts);
            Assert.Equal(1, user.BlockCount);

            userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public async Task Handle_Should_Reset_Failed_Login_Attempts_After_Successful_Login()
        {
            // Arrange
            var passwordHasherMock = new Mock<IPasswordHasher>();
            var userRepositoryMock = new Mock<IUserRepository>();
            var jwtGeneratorMock = new Mock<IJwtGenerator>();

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

            user.RecordFailedLogin();
            user.RecordFailedLogin();

            userRepositoryMock
                .Setup(x => x.GetByUsernameAsync("testuser"))
                .ReturnsAsync(user);

            userRepositoryMock
                .Setup(x => x.UpdateAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

            passwordHasherMock
                .Setup(x => x.Verify("123456", "hashedPassword"))
                .Returns(true);

            jwtGeneratorMock
                .Setup(x => x.GenerateToken(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns("fake-jwt-token");

            var command = new LoginCommand
            {
                Username = "testuser",
                Password = "123456"
            };

            var handler = new LoginHandler(
                userRepositoryMock.Object,
                passwordHasherMock.Object,
                jwtGeneratorMock.Object
            );

            // Act
            var result = await handler.Handle(command);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(0, user.FailedLoginAttempts);
            Assert.False(user.IsBlocked);

            userRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public void RecordFailedLogin_Should_Increase_BlockCount_On_New_Block()
        {
            // Arrange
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

            // first block
            for (int i = 0; i < 5; i++)
            {
                user.RecordFailedLogin();
            }

            Assert.True(user.IsBlocked);
            Assert.Equal(1, user.BlockCount);

            user.Unblock();

            // second block
            for (int i = 0; i < 5; i++)
            {
                user.RecordFailedLogin();
            }

            // Assert
            Assert.True(user.IsBlocked);
            Assert.Equal(2, user.BlockCount);
        }
    }
}