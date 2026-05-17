using BookHeaven.DTOs;
using BookHeaven.Extensions;
using BookHeaven.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QRCoder;

namespace BookHeaven.Controllers;

[ApiController]
[Route("api/acquire-requests")]
[Authorize]
public class AcquireRequestsController : ControllerBase
{
    private readonly IAcquireRequestService _service;

    public AcquireRequestsController(IAcquireRequestService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create(AcquireRequestCreateDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto, User.GetUserId());
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMy() =>
        Ok(await _service.GetMyAsync(User.GetUserId()));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var request = await _service.GetByIdAsync(id);
        if (request == null) return NotFound();

        var userId = User.GetUserId();
        var isAdmin = User.IsInRole("Admin");

        if (!isAdmin && request.UserId != userId)
            return Forbid();

        return Ok(request);
    }

    [HttpGet("{id:guid}/qrcode")]
    public IActionResult GetQrCode(Guid id)
    {
        using var generator = new QRCodeGenerator();
        var data = generator.CreateQrCode(id.ToString(), QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(data);
        return File(qrCode.GetGraphic(10), "image/png");
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllAsync());

    [HttpPatch("{id:guid}/review")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Review(Guid id, ReviewAcquireRequestDto dto)
    {
        try
        {
            var result = await _service.ReviewAsync(id, dto, User.GetUserId());
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
