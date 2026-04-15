using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToursApp.Users.Application.Features.Authentication.Register;

public class RegisterTouristResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
}
