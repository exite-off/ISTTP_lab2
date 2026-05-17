using BookHeaven.Data;
using BookHeaven.DTOs;
using BookHeaven.Models;
using BookHeaven.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookHeaven.Services;

public class ExchangeLogService : IExchangeLogService
{
    private readonly BookHeavenDbContext _context;

    public ExchangeLogService(BookHeavenDbContext context) => _context = context;

    public async Task<List<ExchangeLogDto>> GetAllAsync()
    {
        var logs = await _context.ExchangeLogs
            .Include(l => l.Book)
            .Include(l => l.User)
            .Include(l => l.Admin)
            .OrderByDescending(l => l.LoggedAt)
            .ToListAsync();

        return logs.Select(ToDto).ToList();
    }

    public async Task<List<ExchangeLogDto>> GetByUserAsync(Guid userId)
    {
        var logs = await _context.ExchangeLogs
            .Include(l => l.Book)
            .Include(l => l.User)
            .Include(l => l.Admin)
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.LoggedAt)
            .ToListAsync();

        return logs.Select(ToDto).ToList();
    }

    private static ExchangeLogDto ToDto(ExchangeLog l) => new(
        l.Id, l.Type,
        l.BookId, l.Book.Title,
        l.UserId, l.User.Name,
        l.AdminId, l.Admin.Name,
        l.RequestId, l.LoggedAt, l.Notes
    );
}
