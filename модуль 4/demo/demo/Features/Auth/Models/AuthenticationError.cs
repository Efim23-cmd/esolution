using FluentResults;

namespace demo.Features.Auth.Models
{
    public class AuthenticationError : Error
    {
        public AuthenticationError(string message, bool shouldResetCaptcha = false)
            : base(message)
        {
            ShouldResetCaptcha = shouldResetCaptcha;
        }

        public bool ShouldResetCaptcha { get; }
    }
}
