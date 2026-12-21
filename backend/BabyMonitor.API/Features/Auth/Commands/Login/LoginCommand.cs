using MediatR;

namespace BabyMonitor.API.Features.Auth.Commands.Login;

public class LoginCommand : IRequest<bool>
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}