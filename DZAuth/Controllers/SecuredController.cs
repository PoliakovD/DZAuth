using DZAuth.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DZAuth.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SecuredController : ControllerBase
{
    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        return Ok(new
        {
            username = User.Identity?.Name,
            role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value,
            claims = User.Claims.Select(c => new { c.Type, c.Value })
        });
    }

    [HttpGet("user-area")]
    [Authorize(Roles = Roles.User + "," + Roles.Admin)]
    public IActionResult UserArea() =>
        Ok(new { message = $"Hello, {User.Identity?.Name}. This is a user/admin-only area." });

    [HttpGet("admin-area")]
    [Authorize(Roles = Roles.Admin)]
    public IActionResult AdminArea() =>
        Ok(new { message = $"Hello, admin {User.Identity?.Name}. This is admin-only." });
}
