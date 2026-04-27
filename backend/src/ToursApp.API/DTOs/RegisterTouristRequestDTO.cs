using ToursApp.Users.Core.Domain.Users.Enums;

namespace ToursApp.API.DTOs
{
    public class RegisterTouristRequestDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<Interest> Interests { get; set; } = new();
        public bool WantsRecommendations { get; set; }
    }
}
