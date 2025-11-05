using StockManagmentPortfolio.Models;

namespace StockManagmentPortfolio.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(string username, string email, string password);
        Task<User?> LoginAsync(string email, string password);
        Task<string?> GenerateTokenAsync(User user);
    }
}
