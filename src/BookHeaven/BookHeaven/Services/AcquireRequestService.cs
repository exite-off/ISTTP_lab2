using BookHeaven.Data;
using BookHeaven.DTOs;
using BookHeaven.Models;
using BookHeaven.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookHeaven.Services;

public class AcquireRequestService : IAcquireRequestService
{
    private readonly BookHeavenDbContext _context;

    public AcquireRequestService(BookHeavenDbContext context) => _context = context;

    public async Task<AcquireRequestDto> CreateAsync(AcquireRequestCreateDto dto, Guid userId)
    {
        var books = await _context.Books
            .Where(b => dto.BookIds.Contains(b.Id) && b.IsAvailable)
            .ToListAsync();

        if (books.Count != dto.BookIds.Count)
            throw new InvalidOperationException("One or more books are unavailable or do not exist.");

        var totalPoints = books.Sum(b => b.PointsPrice);

        var user = await _context.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("User not found.");

        if (user.PointsBalance < totalPoints)
            throw new InvalidOperationException("Insufficient points balance.");

        var request = new AcquireRequest
        {
            UserId = userId,
            TotalPoints = totalPoints,
            Status = RequestStatus.Submitted
        };

        foreach (var book in books)
            request.AcquireRequestItems.Add(new AcquireRequestItem { BookId = book.Id });

        _context.AcquireRequests.Add(request);
        await _context.SaveChangesAsync();

        return await BuildDtoAsync(request.Id);
    }

    public async Task<AcquireRequestDto?> GetByIdAsync(Guid id)
    {
        var exists = await _context.AcquireRequests.AnyAsync(r => r.Id == id);
        return exists ? await BuildDtoAsync(id) : null;
    }

    public async Task<List<AcquireRequestDto>> GetMyAsync(Guid userId)
    {
        var ids = await _context.AcquireRequests
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => r.Id)
            .ToListAsync();

        var result = new List<AcquireRequestDto>();
        foreach (var id in ids)
            result.Add(await BuildDtoAsync(id));

        return result;
    }

    public async Task<List<AcquireRequestDto>> GetAllAsync()
    {
        var ids = await _context.AcquireRequests
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => r.Id)
            .ToListAsync();

        var result = new List<AcquireRequestDto>();
        foreach (var id in ids)
            result.Add(await BuildDtoAsync(id));

        return result;
    }

    public async Task<AcquireRequestDto> ReviewAsync(Guid id, ReviewAcquireRequestDto dto, Guid adminId)
    {
        var request = await _context.AcquireRequests
            .Include(r => r.AcquireRequestItems)
            .ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new InvalidOperationException("Request not found.");

        if (request.Status != RequestStatus.Submitted)
            throw new InvalidOperationException("Request is already reviewed.");

        request.ReviewedAt = DateTime.UtcNow;

        if (!dto.Confirm)
        {
            request.Status = RequestStatus.Rejected;
            await _context.SaveChangesAsync();
            return await BuildDtoAsync(id);
        }

        var user = await _context.Users.FindAsync(request.UserId)
            ?? throw new InvalidOperationException("User not found.");

        // re-check balance at confirmation time
        if (user.PointsBalance < request.TotalPoints)
            throw new InvalidOperationException("User has insufficient points.");

        user.PointsBalance -= request.TotalPoints;

        foreach (var item in request.AcquireRequestItems)
        {
            item.Book.IsAvailable = false;

            _context.ExchangeLogs.Add(new ExchangeLog
            {
                Type = LogType.BookGiven,
                BookId = item.BookId,
                UserId = request.UserId,
                AdminId = adminId,
                RequestId = request.Id
            });
        }

        request.Status = RequestStatus.Confirmed;
        await _context.SaveChangesAsync();

        return await BuildDtoAsync(id);
    }

    private async Task<AcquireRequestDto> BuildDtoAsync(Guid id)
    {
        var request = await _context.AcquireRequests
            .Include(r => r.AcquireRequestItems)
            .ThenInclude(i => i.Book)
            .FirstAsync(r => r.Id == id);

        var items = request.AcquireRequestItems
            .Select(i => new AcquireRequestItemDto(
                i.Id,
                new BookSummaryDto(i.Book.Id, i.Book.Title, i.Book.Year, i.Book.PointsPrice, i.Book.IsAvailable)))
            .ToList();

        return new AcquireRequestDto(
            request.Id, request.UserId, request.Status,
            request.CreatedAt, request.ReviewedAt,
            request.TotalPoints, items);
    }
}
