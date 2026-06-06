using CommunityToolkit.Mvvm.ComponentModel;
using demo.Features.Users.Services;

namespace demo.Features.Users.ViewModels
{
    public class UserViewModel : ObservableObject
    {
        public UserViewModel(IUserSession userSession)
        {
            var login = userSession.CurrentUser?.Login ?? string.Empty;
            WelcomeText = $"Добро пожаловать, {login}!";
        }

        public string WelcomeText { get; }
    }
}
