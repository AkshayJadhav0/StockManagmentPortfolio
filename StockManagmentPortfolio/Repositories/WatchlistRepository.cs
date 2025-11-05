using Microsoft.EntityFrameworkCore;
using StockManagmentPortfolio.Models;
using System;

namespace StockManagmentPortfolio.Repositories
{
    public class WatchlistRepository : IWatchlistRepository
    {

        private readonly StockPortfolioDbContext _context;

        public WatchlistRepository(StockPortfolioDbContext context)
        {
            _context = context;
        }

        public async Task<Watchlist?> GetByIdAsync(int watchlistId)
        {
            return await _context.Watchlists
                                 .Include(w => w.Stock)
                                 .FirstOrDefaultAsync(w => w.WatchlistId == watchlistId);
        }

        public async Task<IEnumerable<Watchlist>> GetByUserIdAsync(int userId)
        {
            return await _context.Watchlists
                                 .Include(w => w.Stock)
                                 .Where(w => w.UserId == userId)
                                 .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int userId, int stockId)
        {
            return await _context.Watchlists.AnyAsync(w => w.UserId == userId && w.StockId == stockId);
        }

        public async Task AddAsync(Watchlist item)
        {
            await _context.Watchlists.AddAsync(item);
        }

        public async Task DeleteAsync(int watchlistId)
        {
            var item = await GetByIdAsync(watchlistId);
            if (item != null)
            {
                _context.Watchlists.Remove(item);
            }
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
