using System.Security.Claims;
using BabyMonitor.API.Features.Auth.Commands.Login;
using MediatR;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BabyMonitor.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(ISender sender) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(AccessTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginCommand command,
        CancellationToken cancellationToken)
    {
        var isValid = await sender.Send(command, cancellationToken);

        if (!isValid)
            return Unauthorized();

        // Identitet pravimo tek kada LoginHandler potvrdi podatke.
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, command.Username),
            new Claim(ClaimTypes.Name, command.Username)
        };

        var identity = new ClaimsIdentity(claims, "Bearer");
        var principal = new ClaimsPrincipal(identity);

        // Shema registrovana u Program.cs izdaje token i zapisuje odgovor.
        return SignIn(principal, "Bearer");
    }
}
