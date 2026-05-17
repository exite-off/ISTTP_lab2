using BookHeaven.DTOs;

namespace BookHeaven.Services.Interfaces;

public interface IAcquireRequestService
{
    Task<AcquireRequestDto> CreateAsync(AcquireRequestCreateDto dto, Guid userId);
    Task<AcquireRequestDto?> GetByIdAsync(Guid id);
    Task<List<AcquireRequestDto>> GetMyAsync(Guid userId);
    Task<List<AcquireRequestDto>> GetAllAsync();
    Task<AcquireRequestDto> ReviewAsync(Guid id, ReviewAcquireRequestDto dto, Guid adminId);
}
