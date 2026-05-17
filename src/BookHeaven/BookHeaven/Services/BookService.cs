using BookHeaven.Data;
using BookHeaven.DTOs;
using BookHeaven.Models;
using BookHeaven.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookHeaven.Services;

public class BookService : IBookService
{
    private readonly BookHeavenDbContext _context;

    public BookService(BookHeavenDbContext context) => _context = context;

    public async Task<List<BookSummaryDto>> GetCatalogAsync() =>
        await _context.Books
            .Where(b => b.IsAvailable)
            .OrderBy(b => b.Title)
            .Select(b => new BookSummaryDto(b.Id, b.Title, b.Year, b.PointsPrice, b.IsAvailable))
            .ToListAsync();

    public async Task<BookDto?> GetByIdAsync(Guid id)
    {
        var book = await _context.Books
            .Include(b => b.Authors)
            .Include(b => b.Genres)
            .FirstOrDefaultAsync(b => b.Id == id);

        return book == null ? null : ToDto(book);
    }

    public async Task<BookDto> CreateAsync(BookCreateDto dto)
    {
        var authors = await _context.Authors
            .Where(a => dto.AuthorIds.Contains(a.Id))
            .ToListAsync();

        var genres = await _context.Genres
            .Where(g => dto.GenreIds.Contains(g.Id))
            .ToListAsync();

        var book = new Book
        {
            Title = dto.Title,
            Year = dto.Year,
            PageCount = dto.PageCount,
            Cover = dto.Cover,
            Condition = dto.Condition,
            IsAvailable = true,
            Authors = authors,
            Genres = genres
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        // reload to get DB-computed PointsPrice
        await _context.Entry(book).ReloadAsync();
        await _context.Entry(book).Collection(b => b.Authors).LoadAsync();
        await _context.Entry(book).Collection(b => b.Genres).LoadAsync();

        return ToDto(book);
    }

    public PointsPreviewResultDto PreviewPoints(PointsPreviewDto dto) =>
        new(PointsCalculator.Calculate(dto.PageCount, dto.Condition, dto.Cover));

    private static BookDto ToDto(Book b) => new(
        b.Id, b.Title, b.Year, b.PageCount, b.Cover, b.Condition,
        b.PointsPrice, b.IsAvailable,
        b.Authors.Select(a => new AuthorDto(a.Id, a.FullName)).ToList(),
        b.Genres.Select(g => new GenreDto(g.Id, g.Name)).ToList()
    );
}
