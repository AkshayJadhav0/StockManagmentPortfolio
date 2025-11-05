using Microsoft.EntityFrameworkCore;
using StockManagmentPortfolio.Models;
using System;

namespace StockManagmentPortfolio.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly StockPortfolioDbContext _context;

        public StockRepository(StockPortfolioDbContext context)
        {
            _context = context;
        }

        public async Task<Stock?> GetByIdAsync(int id)
        {
            return await _context.Stocks.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Stock>> GetAllAsync()
        {
            return await _context.Stocks.ToListAsync();
        }

        public async Task<IEnumerable<Stock>> GetBySectorAsync(string sector)
        {
            return await _context.Stocks.Where(s => s.Sector == sector).ToListAsync();
        }

        public async Task AddAsync(Stock stock)
        {
            await _context.Stocks.AddAsync(stock);
        }

        public async Task UpdateAsync(Stock stock)
        {
            _context.Stocks.Update(stock);
        }

        public async Task DeleteAsync(int id)
        {
            var stock = await GetByIdAsync(id);
            if (stock != null)
            {
                _context.Stocks.Remove(stock);
            }
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
