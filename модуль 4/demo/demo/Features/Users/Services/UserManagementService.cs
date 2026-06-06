using System.Collections.Generic;
using FluentResults;
using demo.Features.Users.Models;
using demo.Features.Users.Repositories;

namespace demo.Features.Users.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly IUserRepository _userRepository;

        public UserManagementService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IReadOnlyList<User> GetUsers()
        {
            return _userRepository.GetAll();
        }

        public Result AddUser(string login, string password, string role)
        {
            if (_userRepository.ExistsByLogin(login))
            {
                return Result.Fail($"Пользователь с логином \"{login}\" уже существует.");
            }

            _userRepository.Add(new User
            {
                Login = login,
                Password = password,
                Role = role,
                IsBlocked = false,
                FailedAttempts = 0
            });

            return Result.Ok().WithSuccess("Пользователь добавлен.");
        }

        public Result UpdateUser(int id, string login, string password, string role)
        {
            if (_userRepository.ExistsByLogin(login, id))
            {
                return Result.Fail($"Пользователь с логином \"{login}\" уже существует.");
            }

            _userRepository.Update(new User
            {
                Id = id,
                Login = login,
                Password = password,
                Role = role
            });

            return Result.Ok().WithSuccess("Данные обновлены.");
        }

        public Result UnblockUser(User user)
        {
            if (user == null)
            {
                return Result.Fail("Выберите пользователя из таблицы.");
            }

            if (!user.IsBlocked)
            {
                return Result.Ok().WithSuccess(new InfoSuccess("Этот пользователь не заблокирован."));
            }

            _userRepository.Unblock(user.Id);
            return Result.Ok().WithSuccess($"Пользователь \"{user.Login}\" разблокирован.");
        }
    }
}
