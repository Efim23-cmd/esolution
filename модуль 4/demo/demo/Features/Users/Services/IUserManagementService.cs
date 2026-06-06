using System.Collections.Generic;
using FluentResults;
using demo.Features.Users.Models;

namespace demo.Features.Users.Services
{
    public interface IUserManagementService
    {
        IReadOnlyList<User> GetUsers();

        Result AddUser(string login, string password, string role);

        Result UpdateUser(int id, string login, string password, string role);

        Result UnblockUser(User user);
    }
}
