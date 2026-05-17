using BookHeaven.Data;
using BookHeaven.DTOs;
using BookHeaven.Services.Interfaces;

namespace BookHeaven.Services;

public class UserService : IUserService
{
    private readonly BookHeavenDbContext _context;

    public UserService(BookHeavenDbContext context) => _context = context;

    public async Task<UserDto?> GetProfileAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return null;

        return new UserDto(user.Id, user.Name, user.Email, user.Role, user.PointsBalance);
    }
}
