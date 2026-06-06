using FluentResults;
using demo.Features.Users.Models;

namespace demo.Features.Auth.Services
{
    public interface IAuthenticationService
    {
        Result<User> Authenticate(string login, string password, bool isCaptchaSolved);
    }
}
