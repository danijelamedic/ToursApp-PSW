using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToursApp.Users.Core.Domain.Users;

namespace ToursApp.Users.Application.Interfaces;

public interface IUserRepository
{
    Task<bool> ExistsByUsernameAsync(string username);
    Task<bool> ExistsByEmailAsync(string email);
    Task AddAsync(User user);
}
