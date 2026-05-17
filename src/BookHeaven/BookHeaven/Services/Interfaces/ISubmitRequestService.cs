using BookHeaven.DTOs;

namespace BookHeaven.Services.Interfaces;

public interface ISubmitRequestService
{
    Task<SubmitRequestDto> CreateAsync(SubmitRequestCreateDto dto, Guid userId);
    Task<SubmitRequestDto?> GetByIdAsync(Guid id);
    Task<List<SubmitRequestDto>> GetMyAsync(Guid userId);
    Task<List<SubmitRequestDto>> GetAllAsync();
    Task<SubmitRequestDto> ReviewAsync(Guid id, ReviewSubmitRequestDto dto, Guid adminId);
}
