using BookHeaven.DTOs;

namespace BookHeaven.Services.Interfaces;

public interface IExchangeLogService
{
    Task<List<ExchangeLogDto>> GetAllAsync();
    Task<List<ExchangeLogDto>> GetByUserAsync(Guid userId);
}
