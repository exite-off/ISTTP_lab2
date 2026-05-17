using BookHeaven.Models;

namespace BookHeaven.DTOs;

public record UserDto(
    Guid Id,
    string Name,
    string Email,
    UserRole Role,
    decimal PointsBalance
);
