using ToursApp.Users.Core.Domain.Users.Enums;

namespace ToursApp.API.DTOs;

public class UpdateMyProfileRequestDTO
{
    public List<Interest> Interests { get; set; } = new();
    public bool WantsRecommendations { get; set; }
}