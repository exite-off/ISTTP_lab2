using System.ComponentModel.DataAnnotations;
using BookHeaven.Models;

namespace BookHeaven.DTOs;

// one book inside a user's submit request
public record SubmitRequestBookCreateDto(
    [Required, MaxLength(300)] string Title,
    [Required, MaxLength(500)] string Authors,
    [Required, MaxLength(500)] string Genres,
    [Range(1, 2100)] short Year,
    [Range(1, 10000)] int PageCount,
    CoverType Cover,
    BookCondition Condition
);

// user creates a submit request with one or more books
public record SubmitRequestCreateDto(
    [Required, MinLength(1)] List<SubmitRequestBookCreateDto> Books
);

// book details returned inside a submit request response
public record SubmitRequestBookDto(
    Guid Id,
    string Title,
    string Authors,
    string Genres,
    short Year,
    int PageCount,
    CoverType Cover,
    BookCondition Condition,
    decimal EstimatedPoints,
    Guid? CatalogBookId
);

// full submit request returned to user or admin
public record SubmitRequestDto(
    Guid Id,
    Guid UserId,
    RequestStatus Status,
    DateTime CreatedAt,
    DateTime? ReviewedAt,
    string? AdminComment,
    List<SubmitRequestBookDto> Books,
    decimal TotalEstimatedPoints
);

// admin can update condition/cover of a book before confirming
public record SubmitRequestBookUpdateDto(
    Guid Id,
    BookCondition Condition,
    CoverType Cover
);

// admin reviews a submit request: confirm or reject, optionally adjusting books
public record ReviewSubmitRequestDto(
    bool Confirm,
    string? AdminComment,
    List<SubmitRequestBookUpdateDto>? UpdatedBooks
);
