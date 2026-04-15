using Moq;
using ToursApp.Users.Application.Features.Authentication.Register;
using ToursApp.Users.Application.Interfaces;
using ToursApp.Users.Core.Domain.Users;
using ToursApp.Users.Core.Domain.Users.Enums;
using Xunit;

namespace ToursApp.Users.Tests.Features.Authentication.Register;

public class RegisterTouristHandlerTests
{
    [Fact]
    public async Task Handle_Should_Register_Tourist_When_Data_Is_Valid()
    {
        // Arrange
        var userRepositoryMock = new Mock<IUserRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();

        userRepositoryMock
            .Setup(x => x.ExistsByUsernameAsync("danijela"))
            .ReturnsAsync(false);

        userRepositoryMock
            .Setup(x => x.ExistsByEmailAsync("danijela@gmail.com"))
            .ReturnsAsync(false);

        passwordHasherMock
            .Setup(x => x.Hash("sifra123"))
            .Returns("hashed-password");

        var command = new RegisterTouristCommand
        {
            Username = "danijela",
            Password = "sifra123",
            FirstName = "Danijela",
            LastName = "Medic",
            Email = "danijela@gmail.com",
            Interests = new List<Interest> { Interest.Nature, Interest.Food },
            WantsRecommendations = true
        };

        var handler = new RegisterTouristHandler(
            userRepositoryMock.Object,
            passwordHasherMock.Object);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.Success);
        Assert.Null(result.Error);

        userRepositoryMock.Verify(x => x.ExistsByUsernameAsync("danijela"), Times.Once);
        userRepositoryMock.Verify(x => x.ExistsByEmailAsync("danijela@gmail.com"), Times.Once);
        passwordHasherMock.Verify(x => x.Hash("sifra123"), Times.Once);

        userRepositoryMock.Verify(
            x => x.AddAsync(It.Is<User>(u =>
                u.Username == "danijela" &&
                u.PasswordHash == "hashed-password" &&
                u.FirstName == "Danijela" &&
                u.LastName == "Medic" &&
                u.Email == "danijela@gmail.com" &&
                u.Role == UserRole.Tourist &&
                u.WantsRecommendations == true &&
                u.Interests.Count == 2)),
            Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Username_Already_Exists()
    {
        // Arrange
        var userRepositoryMock = new Mock<IUserRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();

        userRepositoryMock
            .Setup(x => x.ExistsByUsernameAsync("danijela"))
            .ReturnsAsync(true);

        var command = new RegisterTouristCommand
        {
            Username = "danijela",
            Password = "sifra123",
            FirstName = "Danijela",
            LastName = "Medic",
            Email = "danijela@gmail.com",
            Interests = new List<Interest> { Interest.Nature },
            WantsRecommendations = true
        };

        var handler = new RegisterTouristHandler(
            userRepositoryMock.Object,
            passwordHasherMock.Object);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Username already exists", result.Error);

        userRepositoryMock.Verify(x => x.ExistsByUsernameAsync("danijela"), Times.Once);
        userRepositoryMock.Verify(x => x.ExistsByEmailAsync(It.IsAny<string>()), Times.Never);
        passwordHasherMock.Verify(x => x.Hash(It.IsAny<string>()), Times.Never);
        userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Email_Already_Exists()
    {
        // Arrange
        var userRepositoryMock = new Mock<IUserRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();

        userRepositoryMock
            .Setup(x => x.ExistsByUsernameAsync("danijela"))
            .ReturnsAsync(false);

        userRepositoryMock
            .Setup(x => x.ExistsByEmailAsync("danijela@gmail.com"))
            .ReturnsAsync(true);

        var command = new RegisterTouristCommand
        {
            Username = "danijela",
            Password = "sifra123",
            FirstName = "Danijela",
            LastName = "Medic",
            Email = "danijela@gmail.com",
            Interests = new List<Interest> { Interest.Nature },
            WantsRecommendations = true
        };

        var handler = new RegisterTouristHandler(
            userRepositoryMock.Object,
            passwordHasherMock.Object);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Email already exists", result.Error);

        userRepositoryMock.Verify(x => x.ExistsByUsernameAsync("danijela"), Times.Once);
        userRepositoryMock.Verify(x => x.ExistsByEmailAsync("danijela@gmail.com"), Times.Once);
        passwordHasherMock.Verify(x => x.Hash(It.IsAny<string>()), Times.Never);
        userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Username_Is_Empty()
    {
        // Arrange
        var userRepositoryMock = new Mock<IUserRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();

        var command = new RegisterTouristCommand
        {
            Username = "",
            Password = "sifra123",
            FirstName = "Danijela",
            LastName = "Medic",
            Email = "danijela@gmail.com",
            Interests = new List<Interest> { Interest.Nature },
            WantsRecommendations = true
        };

        var handler = new RegisterTouristHandler(
            userRepositoryMock.Object,
            passwordHasherMock.Object);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Username is required", result.Error);

        userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Password_Is_Empty()
    {
        // Arrange
        var userRepositoryMock = new Mock<IUserRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();

        var command = new RegisterTouristCommand
        {
            Username = "danijela",
            Password = "",
            FirstName = "Danijela",
            LastName = "Medic",
            Email = "danijela@gmail.com",
            Interests = new List<Interest> { Interest.Nature },
            WantsRecommendations = true
        };

        var handler = new RegisterTouristHandler(
            userRepositoryMock.Object,
            passwordHasherMock.Object);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Password is required", result.Error);

        passwordHasherMock.Verify(x => x.Hash(It.IsAny<string>()), Times.Never);
        userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Email_Is_Empty()
    {
        var userRepositoryMock = new Mock<IUserRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();

        var command = new RegisterTouristCommand
        {
            Username = "danijela",
            Password = "sifra123",
            FirstName = "Danijela",
            LastName = "Medic",
            Email = "",
            Interests = new List<Interest> { Interest.Nature },
            WantsRecommendations = true
        };

        var handler = new RegisterTouristHandler(
            userRepositoryMock.Object,
            passwordHasherMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Email is required", result.Error);

        passwordHasherMock.Verify(x => x.Hash(It.IsAny<string>()), Times.Never);
        userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_FirstName_Is_Empty()
    {
        var userRepositoryMock = new Mock<IUserRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();

        var command = new RegisterTouristCommand
        {
            Username = "danijela",
            Password = "sifra123",
            FirstName = "",
            LastName = "Medic",
            Email = "danijela@gmail.com",
            Interests = new List<Interest> { Interest.Nature },
            WantsRecommendations = true
        };

        var handler = new RegisterTouristHandler(
            userRepositoryMock.Object,
            passwordHasherMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("First name is required", result.Error);

        passwordHasherMock.Verify(x => x.Hash(It.IsAny<string>()), Times.Never);
        userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_LastName_Is_Empty()
    {
        var userRepositoryMock = new Mock<IUserRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();

        var command = new RegisterTouristCommand
        {
            Username = "danijela",
            Password = "sifra123",
            FirstName = "Danijela",
            LastName = "",
            Email = "danijela@gmail.com",
            Interests = new List<Interest> { Interest.Nature },
            WantsRecommendations = true
        };

        var handler = new RegisterTouristHandler(
            userRepositoryMock.Object,
            passwordHasherMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Last name is required", result.Error);

        passwordHasherMock.Verify(x => x.Hash(It.IsAny<string>()), Times.Never);
        userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_Fail_When_Interests_Are_Empty()
    {
        var userRepositoryMock = new Mock<IUserRepository>();
        var passwordHasherMock = new Mock<IPasswordHasher>();

        var command = new RegisterTouristCommand
        {
            Username = "danijela",
            Password = "sifra123",
            FirstName = "Danijela",
            LastName = "Medic",
            Email = "danijela@gmail.com",
            Interests = new List<Interest>(),
            WantsRecommendations = true
        };

        var handler = new RegisterTouristHandler(
            userRepositoryMock.Object,
            passwordHasherMock.Object);

        var result = await handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("At least one interest is required", result.Error);

        passwordHasherMock.Verify(x => x.Hash(It.IsAny<string>()), Times.Never);
        userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
    }
}