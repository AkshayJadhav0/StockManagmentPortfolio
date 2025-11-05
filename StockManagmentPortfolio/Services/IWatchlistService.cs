using StockManagmentPortfolio.Models;

namespace StockManagmentPortfolio.Services
{
    public interface IWatchlistService
    {

        Task<IEnumerable<Watchlist>> GetWatchlistAsync(int userId);
        Task AddStockToWatchlistAsync(int userId, int stockId);
        Task<bool> RemoveStockFromWatchlistAsync(int watchlistId);
    }
}
