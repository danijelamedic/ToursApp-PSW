using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ToursApp.Users.Core.Domain.Users.Enums;

namespace ToursApp.Users.Core.Domain.Users;

public class UserInterest
{
    public long Id { get; private set; }
    public long UserId { get; private set; }
    public Interest Interest { get; private set; }

    protected UserInterest()
    {
    }

    public UserInterest(long userId, Interest interest)
    {
        UserId = userId;
        Interest = interest;
    }
}
