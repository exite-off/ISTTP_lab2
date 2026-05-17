using BookHeaven.DTOs;

namespace BookHeaven.Services.Interfaces;

public interface IBookService
{
    Task<List<BookSummaryDto>> GetCatalogAsync();
    Task<BookDto?> GetByIdAsync(Guid id);
    Task<BookDto> CreateAsync(BookCreateDto dto);
    PointsPreviewResultDto PreviewPoints(PointsPreviewDto dto);
}
