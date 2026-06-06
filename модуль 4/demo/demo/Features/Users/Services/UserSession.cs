using demo.Features.Users.Models;

namespace demo.Features.Users.Services
{
    public class UserSession : IUserSession
    {
        public User CurrentUser { get; private set; }

        public void SetCurrentUser(User user)
        {
            CurrentUser = user;
        }
    }
}
