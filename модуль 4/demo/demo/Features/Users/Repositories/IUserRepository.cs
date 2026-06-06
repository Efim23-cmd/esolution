using System.Collections.Generic;
using demo.Features.Users.Models;

namespace demo.Features.Users.Repositories
{
    public interface IUserRepository
    {
        User GetByLogin(string login);

        IReadOnlyList<User> GetAll();

        bool ExistsByLogin(string login, int? excludedUserId = null);

        void Add(User user);

        void Update(User user);

        void IncrementFailedAttempts(string login);

        void Block(string login);

        void ResetFailedAttempts(string login);

        void Unblock(int id);
    }
}
