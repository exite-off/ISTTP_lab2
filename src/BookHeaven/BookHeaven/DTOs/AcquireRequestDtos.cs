using System.ComponentModel.DataAnnotations;
using BookHeaven.Models;

namespace BookHeaven.DTOs;

// user selects books from catalog by their IDs
public record AcquireRequestCreateDto(
    [Required, MinLength(1)] List<Guid> BookIds
);

public record AcquireRequestItemDto(
    Guid Id,
    BookSummaryDto Book
);

public record AcquireRequestDto(
    Guid Id,
    Guid UserId,
    RequestStatus Status,
    DateTime CreatedAt,
    DateTime? ReviewedAt,
    decimal TotalPoints,
    List<AcquireRequestItemDto> Items
);

// admin confirms or rejects the acquire request
public record ReviewAcquireRequestDto(bool Confirm);
