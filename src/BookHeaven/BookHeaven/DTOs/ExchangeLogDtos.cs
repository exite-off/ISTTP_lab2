using BookHeaven.Models;

namespace BookHeaven.DTOs;

public record ExchangeLogDto(
    Guid Id,
    LogType Type,
    Guid BookId,
    string BookTitle,
    Guid UserId,
    string UserName,
    Guid AdminId,
    string AdminName,
    Guid RequestId,
    DateTime LoggedAt,
    string? Notes
);
