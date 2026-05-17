using BookHeaven.Data;
using BookHeaven.DTOs;
using BookHeaven.Models;
using BookHeaven.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookHeaven.Services;

public class SubmitRequestService : ISubmitRequestService
{
    private readonly BookHeavenDbContext _context;

    public SubmitRequestService(BookHeavenDbContext context) => _context = context;

    public async Task<SubmitRequestDto> CreateAsync(SubmitRequestCreateDto dto, Guid userId)
    {
        var request = new SubmitRequest { UserId = userId, Status = RequestStatus.Submitted };

        foreach (var b in dto.Books)
        {
            request.SubmitRequestBooks.Add(new SubmitRequestBook
            {
                Title = b.Title,
                Authors = b.Authors,
                Genres = b.Genres,
                Year = b.Year,
                PageCount = b.PageCount,
                Cover = b.Cover,
                Condition = b.Condition
            });
        }

        _context.SubmitRequests.Add(request);
        await _context.SaveChangesAsync();

        // reload each book to get DB-computed EstimatedPoints
        foreach (var srb in request.SubmitRequestBooks)
            await _context.Entry(srb).ReloadAsync();

        return ToDto(request);
    }

    public async Task<SubmitRequestDto?> GetByIdAsync(Guid id)
    {
        var request = await LoadAsync(id);
        return request == null ? null : ToDto(request);
    }

    public async Task<List<SubmitRequestDto>> GetMyAsync(Guid userId) =>
        (await _context.SubmitRequests
            .Include(r => r.SubmitRequestBooks)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync())
        .Select(ToDto).ToList();

    public async Task<List<SubmitRequestDto>> GetAllAsync() =>
        (await _context.SubmitRequests
            .Include(r => r.SubmitRequestBooks)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync())
        .Select(ToDto).ToList();

    public async Task<SubmitRequestDto> ReviewAsync(Guid id, ReviewSubmitRequestDto dto, Guid adminId)
    {
        var request = await LoadAsync(id)
            ?? throw new InvalidOperationException("Request not found.");

        if (request.Status != RequestStatus.Submitted)
            throw new InvalidOperationException("Request is already reviewed.");

        request.ReviewedAt = DateTime.UtcNow;
        request.AdminComment = dto.AdminComment;

        if (!dto.Confirm)
        {
            request.Status = RequestStatus.Rejected;
            await _context.SaveChangesAsync();
            return ToDto(request);
        }

        // apply admin's corrections to book condition/cover
        if (dto.UpdatedBooks != null)
        {
            foreach (var update in dto.UpdatedBooks)
            {
                var srb = request.SubmitRequestBooks.FirstOrDefault(b => b.Id == update.Id);
                if (srb != null)
                {
                    srb.Condition = update.Condition;
                    srb.Cover = update.Cover;
                }
            }
        }

        var user = await _context.Users.FindAsync(request.UserId)
            ?? throw new InvalidOperationException("User not found.");

        foreach (var srb in request.SubmitRequestBooks)
        {
            // pre-generate ID so we can reference it in ExchangeLog before saving
            var bookId = Guid.NewGuid();

            _context.Books.Add(new Book
            {
                Id = bookId,
                Title = srb.Title,
                Year = srb.Year,
                PageCount = srb.PageCount,
                Cover = srb.Cover,
                Condition = srb.Condition,
                IsAvailable = true
            });

            srb.CatalogBookId = bookId;

            // use in-memory calculation so we don't need a round-trip per book
            user.PointsBalance += PointsCalculator.Calculate(srb.PageCount, srb.Condition, srb.Cover);

            _context.ExchangeLogs.Add(new ExchangeLog
            {
                Type = LogType.BookReceived,
                BookId = bookId,
                UserId = request.UserId,
                AdminId = adminId,
                RequestId = request.Id
            });
        }

        request.Status = RequestStatus.Confirmed;
        await _context.SaveChangesAsync();

        // reload srb rows to get recalculated EstimatedPoints from DB
        foreach (var srb in request.SubmitRequestBooks)
            await _context.Entry(srb).ReloadAsync();

        return ToDto(request);
    }

    private Task<SubmitRequest?> LoadAsync(Guid id) =>
        _context.SubmitRequests
            .Include(r => r.SubmitRequestBooks)
            .FirstOrDefaultAsync(r => r.Id == id);

    private static SubmitRequestDto ToDto(SubmitRequest r)
    {
        var books = r.SubmitRequestBooks
            .Select(b => new SubmitRequestBookDto(
                b.Id, b.Title, b.Authors, b.Genres, b.Year,
                b.PageCount, b.Cover, b.Condition, b.EstimatedPoints, b.CatalogBookId))
            .ToList();

        return new SubmitRequestDto(
            r.Id, r.UserId, r.Status, r.CreatedAt, r.ReviewedAt,
            r.AdminComment, books, books.Sum(b => b.EstimatedPoints));
    }
}
