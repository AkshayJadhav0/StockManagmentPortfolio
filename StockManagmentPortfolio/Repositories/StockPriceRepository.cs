using Microsoft.EntityFrameworkCore;
using StockManagmentPortfolio.Models;
using System;

namespace StockManagmentPortfolio.Repositories
{
    public class StockPriceRepository
    {
        private readonly StockPortfolioDbContext _context;

        public StockPriceRepository(StockPortfolioDbContext context)
        {
            _context = context;
        }

        public async Task<StockPrice?> GetByIdAsync(int priceId)
        {
            return await _context.StockPrices
                                 .FirstOrDefaultAsync(p => p.PriceId == priceId);
        }

        public async Task<IEnumerable<StockPrice>> GetByStockIdAsync(int stockId)
        {
            return await _context.StockPrices
                                 .Where(p => p.StockId == stockId)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<StockPrice>> GetByDateRangeAsync(int stockId, DateTime startDate, DateTime endDate)
        {
            return await _context.StockPrices
                                 .Where(p => p.StockId == stockId && p.PriceDate >= startDate && p.PriceDate <= endDate)
                                 .ToListAsync();
        }

        public async Task AddAsync(StockPrice price)
        {
            await _context.StockPrices.AddAsync(price);
        }

        public async Task UpdateAsync(StockPrice price)
        {
            _context.StockPrices.Update(price);
        }

        public async Task DeleteAsync(int priceId)
        {
            var price = await GetByIdAsync(priceId);
            if (price != null)
            {
                _context.StockPrices.Remove(price);
            }
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
