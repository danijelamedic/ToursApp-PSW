using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToursApp.Users.Application.Interfaces;
using ToursApp.Users.Core.Domain.Users;
using ToursApp.Users.Core.Domain.Users.Enums;

namespace ToursApp.Users.Application.Features.Authentication.Register;

public class RegisterTouristHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterTouristHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<RegisterTouristResult> Handle(RegisterTouristCommand command)
    {
        if (await _userRepository.ExistsByUsernameAsync(command.Username))
        {
            return new RegisterTouristResult
            {
                Success = false,
                Error = "Username already exists"
            };
        }

        if (await _userRepository.ExistsByEmailAsync(command.Email))
        {
            return new RegisterTouristResult
            {
                Success = false,
                Error = "Email already exists"
            };
        }

        var hashedPassword = _passwordHasher.Hash(command.Password);

        var interests = command.Interests
            .Select(i => new UserInterest(0, i)) // userId će EF posle povezati
            .ToList();

        var user = new User(
            command.Username,
            hashedPassword,
            command.FirstName,
            command.LastName,
            command.Email,
            UserRole.Tourist,
            interests,
            command.WantsRecommendations
        );

        await _userRepository.AddAsync(user);

        return new RegisterTouristResult
        {
            Success = true
        };
    }
}