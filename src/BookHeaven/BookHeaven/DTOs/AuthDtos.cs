using System.ComponentModel.DataAnnotations;
using BookHeaven.Models;

namespace BookHeaven.DTOs;

public record RegisterDto(
    [Required, MaxLength(100)] string Name,
    [Required, EmailAddress, MaxLength(200)] string Email,
    [Required, MinLength(6), MaxLength(100)] string Password
);

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password
);

public record AuthResponseDto(
    string Token,
    Guid UserId,
    string Name,
    UserRole Role
);
