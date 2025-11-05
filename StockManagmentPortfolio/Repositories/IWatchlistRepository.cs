using StockManagmentPortfolio.Models;
using System.Threading.Tasks;

namespace StockManagmentPortfolio.Repositories
{
    public interface IWatchlistRepository
    {
        Task<Watchlist?> GetByIdAsync(int watchlistId);
        Task<IEnumerable<Watchlist>> GetByUserIdAsync(int userId);

        Task<bool> ExistsAsync(int userId, int stockId);

        Task AddAsync(Watchlist item);
        Task DeleteAsync(int watchlistId);

        Task<bool> SaveChangesAsync();
    }
}
