using System.ComponentModel.DataAnnotations;
using BookHeaven.Models;

namespace BookHeaven.DTOs;

public record AuthorDto(Guid Id, string FullName);

public record GenreDto(Guid Id, string Name);

// full book with all details (catalog)
public record BookDto(
    Guid Id,
    string Title,
    short Year,
    int PageCount,
    CoverType Cover,
    BookCondition Condition,
    decimal PointsPrice,
    bool IsAvailable,
    List<AuthorDto> Authors,
    List<GenreDto> Genres
);

// lightweight version for lists / request items
public record BookSummaryDto(
    Guid Id,
    string Title,
    short Year,
    decimal PointsPrice,
    bool IsAvailable
);

// admin creates a catalog book manually
public record BookCreateDto(
    [Required, MaxLength(300)] string Title,
    [Range(1, 2100)] short Year,
    [Range(1, 10000)] int PageCount,
    CoverType Cover,
    BookCondition Condition,
    [Required, MinLength(1)] List<Guid> AuthorIds,
    [Required, MinLength(1)] List<Guid> GenreIds
);

// preview points before creating a submit request
public record PointsPreviewDto(
    [Range(1, 10000)] int PageCount,
    BookCondition Condition,
    CoverType Cover
);

public record PointsPreviewResultDto(decimal EstimatedPoints);
