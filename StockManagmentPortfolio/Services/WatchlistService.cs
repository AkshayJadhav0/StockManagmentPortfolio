using StockManagmentPortfolio.Models;
using StockManagmentPortfolio.Repositories;

namespace StockManagmentPortfolio.Services
{
    public class WatchlistService : IWatchlistService
    {
        private readonly IWatchlistRepository _watchlistRepository;

        public WatchlistService(IWatchlistRepository watchlistRepository)
        {
            _watchlistRepository = watchlistRepository;
        }

        public async Task<IEnumerable<Watchlist>> GetWatchlistAsync(int userId)
        {
            return await _watchlistRepository.GetByUserIdAsync(userId);
        }

        public async Task AddStockToWatchlistAsync(int userId, int stockId)
        {
            // Check if already in watchlist
            if (await _watchlistRepository.ExistsAsync(userId, stockId))
            {
                throw new Exception("Stock is already in your watchlist");
            }

            var watchlistItem = new Watchlist
            {
                UserId = userId,
                StockId = stockId
            };

            await _watchlistRepository.AddAsync(watchlistItem);
            await _watchlistRepository.SaveChangesAsync();
        }

        public async Task<bool> RemoveStockFromWatchlistAsync(int watchlistId)
        {
            await _watchlistRepository.DeleteAsync(watchlistId);
            return await _watchlistRepository.SaveChangesAsync();
        }
    }
}
