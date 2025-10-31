using MiniForum.Infrastructure;
using MiniForum.Infrastructure.Entities;
using MiniForum.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MiniForum.Service.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);
        }

        public async Task<User?> RegisterAsync(string username, string password)
        {
            if (await _context.Users.AnyAsync(u => u.Username == username))
                return null;

            var newUser = new User
            {
                Username = username,
                Password = password,
                Role = "User"
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return newUser;
        }

        public async Task PromoteToModeratorAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.Role = "Moderator";
                await _context.SaveChangesAsync();
            }
        }
    }
}
