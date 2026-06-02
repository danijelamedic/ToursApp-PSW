using Moq;
using ToursApp.BuildingBlocks.Core.Emails;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;
using ToursApp.Tours.Core.Domain.Tours.Enums;
using ToursApp.Tours.Infrastructure.Services;
using ToursApp.Users.Application.Interfaces;
using ToursApp.Users.Core.Domain.Users;
using ToursApp.Users.Core.Domain.Users.Enums;

namespace ToursApp.Tours.Tests.Features.Tours.TourRecommendations
{
    public class TourRecommendationServiceTest
    {
        [Fact]
        public async Task NotifyInterestedTourists_Should_Send_Email_When_Interest_Matches()
        {
            var userRepositoryMock = new Mock<IUserRepository>();
            var emailServiceMock = new Mock<IEmailService>();
            var tourRepositoryMock = new Mock<ITourRepository>();

            var tourist = new User(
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

            var tour = new Tour(
                "Nature Tour",
                "Description",
                TourDifficulty.Easy,
                TourCategory.Nature,
                100,
                DateTime.UtcNow.AddDays(5),
                1);

            userRepositoryMock
                .Setup(x => x.GetTouristsForRecommendationsAsync())
                .ReturnsAsync(new List<User> { tourist });

            tourRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(tour);

            var service = new TourRecommendationService(
                tourRepositoryMock.Object,
                userRepositoryMock.Object,
                emailServiceMock.Object);

            await service.SendRecommendationsAsync(1);

            emailServiceMock.Verify(
                x => x.SendEmailAsync(
                    tourist.Email,
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Once);
        }

        [Fact]
        public async Task NotifyInterestedTourists_Should_Not_Send_Email_When_Interest_Does_Not_Match()
        {
            var userRepositoryMock = new Mock<IUserRepository>();
            var emailServiceMock = new Mock<IEmailService>();
            var tourRepositoryMock = new Mock<ITourRepository>();

            var tourist = new User(
                "tourist",
                "hash",
                "Pera",
                "Peric",
                "pera@test.com",
                UserRole.Tourist,
                new List<UserInterest>
                {
                    new UserInterest(1, Interest.Food)
                },
                true);

            var tour = new Tour(
                "Nature Tour",
                "Description",
                TourDifficulty.Easy,
                TourCategory.Nature,
                100,
                DateTime.UtcNow.AddDays(5),
                1);

            userRepositoryMock
                .Setup(x => x.GetTouristsForRecommendationsAsync())
                .ReturnsAsync(new List<User> { tourist });

            tourRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(tour);

            var service = new TourRecommendationService(
                tourRepositoryMock.Object,
                userRepositoryMock.Object,
                emailServiceMock.Object);

            await service.SendRecommendationsAsync(1);

            emailServiceMock.Verify(
                x => x.SendEmailAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public async Task NotifyInterestedTourists_Should_Not_Send_Email_When_Recommendations_Are_Disabled()
        {
            var userRepositoryMock = new Mock<IUserRepository>();
            var emailServiceMock = new Mock<IEmailService>();
            var tourRepositoryMock = new Mock<ITourRepository>();

            var tourist = new User(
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
                false);

            var tour = new Tour(
                "Nature Tour",
                "Description",
                TourDifficulty.Easy,
                TourCategory.Nature,
                100,
                DateTime.UtcNow.AddDays(5),
                1);

            userRepositoryMock
                .Setup(x => x.GetTouristsForRecommendationsAsync())
                .ReturnsAsync(new List<User> { tourist });

            tourRepositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(tour);

            var service = new TourRecommendationService(
                tourRepositoryMock.Object,
                userRepositoryMock.Object,
                emailServiceMock.Object);

            await service.SendRecommendationsAsync(1);

            emailServiceMock.Verify(
                x => x.SendEmailAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never);
        }
    }
}
