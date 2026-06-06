using demo.Features.Users.Models;

namespace demo.Features.Users.Services
{
    public interface IUserSession
    {
        User CurrentUser { get; }

        void SetCurrentUser(User user);
    }
}
