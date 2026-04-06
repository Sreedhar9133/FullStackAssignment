using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StudentManagementSystem.Application.Common;
using StudentManagementSystem.Application.DTOs.Auth;
using StudentManagementSystem.Application.Interfaces;
using StudentManagementSystem.Application.Options;

namespace StudentManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(
    IOptions<DemoUserOptions> demoUserOptions,
    ITokenService tokenService,
    ILogger<AuthController> logger) : ControllerBase
{
    private readonly DemoUserOptions _demoUser = demoUserOptions.Value;

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public ActionResult<ApiResponse<AuthResponse>> Login([FromBody] AuthRequest request)
    {
        if (!string.Equals(request.Username, _demoUser.Username, StringComparison.Ordinal) ||
            !string.Equals(request.Password, _demoUser.Password, StringComparison.Ordinal))
        {
            logger.LogWarning("Invalid login attempt for username {Username}.", request.Username);
            return Unauthorized(ApiResponse<object>.Fail("Invalid username or password."));
        }

        var (token, expiresAtUtc) = tokenService.GenerateToken(request.Username);

        logger.LogInformation("JWT token generated for user {Username}.", request.Username);

        return Ok(ApiResponse<AuthResponse>.Ok(
            new AuthResponse
            {
                AccessToken = token,
                ExpiresAtUtc = expiresAtUtc
            },
            "Login successful."));
    }
}
