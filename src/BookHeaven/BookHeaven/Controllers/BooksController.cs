using BookHeaven.DTOs;
using BookHeaven.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookHeaven.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookService _books;

    public BooksController(IBookService books) => _books = books;

    // anyone can browse the catalog
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetCatalog() =>
        Ok(await _books.GetCatalogAsync());

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
    {
        var book = await _books.GetByIdAsync(id);
        return book == null ? NotFound() : Ok(book);
    }

    // preview points before creating a submit request
    [HttpPost("preview-points")]
    [Authorize]
    public IActionResult PreviewPoints(PointsPreviewDto dto) =>
        Ok(_books.PreviewPoints(dto));

    // admin manually adds a catalog book
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(BookCreateDto dto)
    {
        var book = await _books.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }
}
