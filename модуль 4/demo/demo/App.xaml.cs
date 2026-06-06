using System.Windows;
using demo.Features.Auth.Views;
using demo.Infrastructure.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace demo
{
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _serviceProvider = AppCompositionRoot.Build();

            var loginWindow = _serviceProvider.GetRequiredService<LoginWindow>();
            loginWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}
