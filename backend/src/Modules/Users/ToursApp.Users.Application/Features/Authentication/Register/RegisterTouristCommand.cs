using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToursApp.Users.Core.Domain.Users.Enums;

namespace ToursApp.Users.Application.Features.Authentication.Register;
public class RegisterTouristCommand
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<Interest> Interests { get; set; } = new();
    public bool WantsRecommendations { get; set; }
}
