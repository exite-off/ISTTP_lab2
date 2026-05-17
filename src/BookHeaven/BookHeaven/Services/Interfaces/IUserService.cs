using BookHeaven.DTOs;

namespace BookHeaven.Services.Interfaces;

public interface IUserService
{
    Task<UserDto?> GetProfileAsync(Guid userId);
}
