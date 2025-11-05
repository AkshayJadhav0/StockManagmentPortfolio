using StockManagmentPortfolio.Models;

namespace StockManagmentPortfolio.Repositories
{
    public interface IStockPriceRepository
    {
        Task<StockPrice?> GetByIdAsync(int priceId);
        Task<IEnumerable<StockPrice>> GetByStockIdAsync(int stockId);
        Task<IEnumerable<StockPrice>> GetByDateRangeAsync(int stockId, DateTime startDate, DateTime endDate);

        Task AddAsync(StockPrice price);
        Task UpdateAsync(StockPrice price);
        Task DeleteAsync(int priceId);

        Task<bool> SaveChangesAsync();
    }
}
