using MiniForum.Infrastructure.Entities;

namespace MiniForum.Service.Interfaces
{
    public interface IAuthService
    {
        Task<User?> AuthenticateAsync(string username, string password);
        Task<User?> RegisterAsync(string username, string password);
        Task PromoteToModeratorAsync(int userId);
    }
}
