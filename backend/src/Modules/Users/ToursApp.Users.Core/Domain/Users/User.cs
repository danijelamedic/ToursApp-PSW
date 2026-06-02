using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToursApp.Users.Core.Domain.Users.Enums;

namespace ToursApp.Users.Core.Domain.Users;
public class User
{
    public long Id { get; private set; }
    public string Username { get; private set; }
    public string PasswordHash { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public UserRole Role { get; private set; }
    public List<UserInterest> Interests { get; private set; }
    public bool WantsRecommendations { get; private set; }
    public int FailedLoginAttempts { get; private set; }
    public bool IsBlocked { get; private set; }
    public int BlockCount { get; private set; }
    public decimal BonusPoints { get; private set; } = 0;

    protected User()
    {
        Username = string.Empty;
        PasswordHash = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
        Email = string.Empty;
        Interests = new List<UserInterest>();
        BonusPoints = 0;
    }

    public User(
        string username, string passwordHash, string firstName, string lastName,
        string email, UserRole role, List<UserInterest> interests, bool wantsRecommendations)
    {
        Username = username;
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Role = role;
        Interests = interests ?? new List<UserInterest>();
        WantsRecommendations = wantsRecommendations;

        FailedLoginAttempts = 0;
        IsBlocked = false;
        BlockCount = 0;
    }

    public void RecordFailedLogin()
    {
        FailedLoginAttempts++;

        if (FailedLoginAttempts >= 5 && !IsBlocked)
        {
            Block();
        }
    }
    private void Block()
    {
        IsBlocked = true;
        FailedLoginAttempts = 0;
        BlockCount++;
    }

    public bool CanBeUnblocked()
    {
        return BlockCount < 3;
    }

    public void ResetFailedLoginAttempts()
    {
        FailedLoginAttempts = 0;
    }

    public void Unblock()
    {
        if (!CanBeUnblocked())
            throw new InvalidOperationException("User cannot be unblocked after the third block.");

        IsBlocked = false;
        FailedLoginAttempts = 0;
    }

    public void AddBonusPoints(decimal points)
    {
        if (points <= 0)
            throw new ArgumentException("Bonus points must be greater than zero.");

        BonusPoints += points;
    }

    public void UseBonusPoints(decimal points)
    {
        if (points < 0)
            throw new ArgumentException("Bonus points cannot be negative.");

        if (points > BonusPoints)
            throw new InvalidOperationException("Not enough bonus points.");

        BonusPoints -= points;
    }

    public void UpdateProfile(List<UserInterest> interests, bool wantsRecommendations)
    {
        Interests.Clear();

        foreach (var interest in interests.DistinctBy(i => i.Interest))
        {
            Interests.Add(interest);
        }

        WantsRecommendations = wantsRecommendations;
    }
}