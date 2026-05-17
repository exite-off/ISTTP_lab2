using BookHeaven.DTOs;
using BookHeaven.Extensions;
using BookHeaven.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QRCoder;

namespace BookHeaven.Controllers;

[ApiController]
[Route("api/submit-requests")]
[Authorize]
public class SubmitRequestsController : ControllerBase
{
    private readonly ISubmitRequestService _service;

    public SubmitRequestsController(ISubmitRequestService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Create(SubmitRequestCreateDto dto)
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

    // current user's own requests
    [HttpGet("my")]
    public async Task<IActionResult> GetMy() =>
        Ok(await _service.GetMyAsync(User.GetUserId()));

    // single request — accessible to owner or admin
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

    // QR code for the request ID — user shows it to admin at the exchange point
    [HttpGet("{id:guid}/qrcode")]
    public IActionResult GetQrCode(Guid id)
    {
        using var generator = new QRCodeGenerator();
        var data = generator.CreateQrCode(id.ToString(), QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(data);
        return File(qrCode.GetGraphic(10), "image/png");
    }

    // admin: all requests
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllAsync());

    // admin: confirm or reject
    [HttpPatch("{id:guid}/review")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Review(Guid id, ReviewSubmitRequestDto dto)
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
