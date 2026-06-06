using Microsoft.Extensions.DependencyInjection;
using demo.Features.Auth.Services;
using demo.Features.Auth.ViewModels;
using demo.Features.Auth.Views;
using demo.Features.Users.Repositories;
using demo.Features.Users.Services;
using demo.Features.Users.ViewModels;
using demo.Features.Users.Views;
using demo.Infrastructure.Data;
using demo.Infrastructure.Navigation;

namespace demo.Infrastructure.DependencyInjection
{
    public static class AppCompositionRoot
    {
        public static ServiceProvider Build()
        {
            var services = new ServiceCollection();

            services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
            services.AddSingleton<IUserRepository, SqlUserRepository>();
            services.AddSingleton<IAuthenticationService, AuthenticationService>();
            services.AddSingleton<IPuzzleCaptchaService, PuzzleCaptchaService>();
            services.AddSingleton<IUserManagementService, UserManagementService>();
            services.AddSingleton<IUserSession, UserSession>();
            services.AddSingleton<IWindowNavigator, WindowNavigator>();

            services.AddTransient<LoginViewModel>();
            services.AddTransient<AdminViewModel>();
            services.AddTransient<UserViewModel>();

            services.AddTransient<LoginWindow>();
            services.AddTransient<AdminWindow>();
            services.AddTransient<UserWindow>();

            return services.BuildServiceProvider();
        }
    }
}
