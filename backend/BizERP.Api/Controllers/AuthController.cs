using System.Security.Claims;
using BizERP.Application.DTOs;
using BizERP.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BizERP.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await auth.LoginAsync(
            request,
            cancellationToken
        );

        return result is null
            ? Unauthorized(new
            {
                success = false,
                message = "Invalid credentials"
            })
            : Ok(new
            {
                success = true,
                data = result
            });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(
        CancellationToken cancellationToken)
    {
        var id = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var result = await auth.MeAsync(id, cancellationToken);

        return result is null
            ? NotFound()
            : Ok(new
            {
                success = true,
                data = result
            });
    }
}
