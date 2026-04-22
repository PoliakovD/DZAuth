using DZAuth.Models;
using DZAuth.Services;
using Microsoft.AspNetCore.Mvc;

namespace DZAuth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserStore _users;
    private readonly IJwtTokenService _tokens;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IUserStore users, IJwtTokenService tokens, ILogger<AuthController> logger)
    {
        _users = users;
        _tokens = tokens;
        _logger = logger;
    }

    [HttpPost("register")]
    public ActionResult<TokenResponse> Register([FromBody] RegisterRequest request)
    {
        if (_users.FindByUsername(request.Username) is not null)
            return Conflict(new { message = $"User '{request.Username}' already exists." });

        var role = request.Role is Roles.Admin or Roles.User ? request.Role : Roles.User;
        var user = _users.Create(request.Username, request.Password, role);

        _logger.LogInformation("User registered: {Username} with role {Role}", user.Username, user.Role);

        return Ok(_tokens.CreateToken(user));
    }

    [HttpPost("login")]
    public ActionResult<TokenResponse> Login([FromBody] LoginRequest request)
    {
        var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var user = _users.FindByUsername(request.Username);

        if (user is null || !_users.VerifyPassword(user, request.Password))
        {
            _logger.LogWarning("Failed login attempt for '{Username}' from {RemoteIp}",
                request.Username, remoteIp);
            return Unauthorized(new { message = "Invalid username or password." });
        }

        _logger.LogInformation("Successful login for '{Username}' from {RemoteIp}",
            user.Username, remoteIp);

        return Ok(_tokens.CreateToken(user));
    }
}
