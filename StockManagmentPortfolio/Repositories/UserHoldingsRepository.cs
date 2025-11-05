using Microsoft.EntityFrameworkCore;
using StockManagmentPortfolio.Models;
using System;

namespace StockManagmentPortfolio.Repositories
{
    public class UserHoldingsRepository
    {
        private readonly StockPortfolioDbContext _context;

        public UserHoldingsRepository(StockPortfolioDbContext context)
        {
            _context = context;
        }

        public async Task<UserHolding?> GetByIdAsync(int holdingId)
        {
            return await _context.UserHoldings
                                 .Include(h => h.Stock)     // join for display
                                 .FirstOrDefaultAsync(h => h.HoldingId == holdingId);
        }

        public async Task<IEnumerable<UserHolding>> GetByUserIdAsync(int userId)
        {
            return await _context.UserHoldings
                                 .Include(h => h.Stock)
                                 .Where(h => h.UserId == userId)
                                 .ToListAsync();
        }

        public async Task AddAsync(UserHolding holding)
        {
            await _context.UserHoldings.AddAsync(holding);
        }

        public async Task UpdateAsync(UserHolding holding)
        {
            _context.UserHoldings.Update(holding);
        }

        public async Task DeleteAsync(int holdingId)
        {
            var entity = await GetByIdAsync(holdingId);
            if (entity != null)
            {
                _context.UserHoldings.Remove(entity);
            }
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync()) > 0;
        }
    }
}
