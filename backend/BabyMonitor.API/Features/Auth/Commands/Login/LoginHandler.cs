using MediatR;
using Microsoft.AspNetCore.Identity;

namespace BabyMonitor.API.Features.Auth.Commands.Login;

public class LoginHandler(IConfiguration configuration): IRequestHandler<LoginCommand, bool>
{
    public Task<bool> Handle( LoginCommand request, CancellationToken cancellationToken)
    {
        var username = configuration["Auth:Username"];
        var passwordHash = configuration["Auth:PasswordHash"];

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(passwordHash) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return Task.FromResult(false);
        }

        var hasher = new PasswordHasher<string>();

        var result = hasher.VerifyHashedPassword(
            username,
            passwordHash,
            request.Password);

        return Task.FromResult(
            request.Username == username &&
            result != PasswordVerificationResult.Failed);
    }
}