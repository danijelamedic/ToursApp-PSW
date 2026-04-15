using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToursApp.Users.Application.Features.Authentication.Login;
public class LoginResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
}
