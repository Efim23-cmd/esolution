using System;
using System.Linq;
using System.Windows;
using demo.Features.Users.Models;
using demo.Features.Users.Services;
using demo.Features.Users.Views;
using Microsoft.Extensions.DependencyInjection;

namespace demo.Infrastructure.Navigation
{
    public class WindowNavigator : IWindowNavigator
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IUserSession _userSession;

        public WindowNavigator(IServiceProvider serviceProvider, IUserSession userSession)
        {
            _serviceProvider = serviceProvider;
            _userSession = userSession;
        }

        public void ShowMainWindow()
        {
            if (_userSession.CurrentUser == null)
            {
                throw new InvalidOperationException("Не удалось открыть следующее окно без активной пользовательской сессии.");
            }

            var currentWindow = Application.Current.Windows
                .OfType<Window>()
                .SingleOrDefault(openWindow => openWindow.IsActive);

            Window targetWindow = _userSession.CurrentUser.Role == UserRoles.Administrator
                ? (Window)_serviceProvider.GetRequiredService<AdminWindow>()
                : _serviceProvider.GetRequiredService<UserWindow>();

            targetWindow.Show();
            currentWindow?.Close();
        }
    }
}
