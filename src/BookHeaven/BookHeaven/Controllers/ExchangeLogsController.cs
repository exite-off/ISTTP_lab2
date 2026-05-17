using BookHeaven.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookHeaven.Controllers;

[ApiController]
[Route("api/exchange-logs")]
[Authorize(Roles = "Admin")]
public class ExchangeLogsController : ControllerBase
{
    private readonly IExchangeLogService _logs;

    public ExchangeLogsController(IExchangeLogService logs) => _logs = logs;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _logs.GetAllAsync());

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUser(Guid userId) =>
        Ok(await _logs.GetByUserAsync(userId));
}
