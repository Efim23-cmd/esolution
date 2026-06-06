using FluentResults;
using demo.Features.Auth.Models;
using demo.Features.Users.Models;
using demo.Features.Users.Repositories;

namespace demo.Features.Auth.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;

        public AuthenticationService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public Result<User> Authenticate(string login, string password, bool isCaptchaSolved)
        {
            var user = _userRepository.GetByLogin(login);

            if (user == null)
            {
                return Result.Fail<User>(new AuthenticationError(
                    "Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные."));
            }

            if (user.IsBlocked)
            {
                return Result.Fail<User>(new AuthenticationError("Вы заблокированы. Обратитесь к администратору."));
            }

            var passwordMatches = user.Password == password;

            if (!passwordMatches || !isCaptchaSolved)
            {
                _userRepository.IncrementFailedAttempts(login);
                user.FailedAttempts++;

                if (user.FailedAttempts >= 3)
                {
                    _userRepository.Block(login);
                    return Result.Fail<User>(new AuthenticationError("Вы заблокированы. Обратитесь к администратору."));
                }

                var reason = string.Empty;

                if (!isCaptchaSolved)
                {
                    reason += "Капча не пройдена. ";
                }

                if (!passwordMatches)
                {
                    reason += "Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные.";
                }

                return Result.Fail<User>(new AuthenticationError(reason.Trim(), true));
            }

            _userRepository.ResetFailedAttempts(login);
            return Result.Ok(user);
        }
    }
}
