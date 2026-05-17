using BookHeaven.Extensions;
using BookHeaven.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookHeaven.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users) => _users = users;

    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var profile = await _users.GetProfileAsync(User.GetUserId());
        return profile == null ? NotFound() : Ok(profile);
    }
}
