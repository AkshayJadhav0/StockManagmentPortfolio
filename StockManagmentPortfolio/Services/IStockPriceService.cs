using StockManagmentPortfolio.Models;

namespace StockManagmentPortfolio.Services
{
    public interface IStockPriceService
    {
        Task<IEnumerable<StockPrice>> GetPricesByStockIdAsync(int stockId);
        Task<IEnumerable<StockPrice>> GetPricesByDateRangeAsync(int stockId, DateTime startDate, DateTime endDate);
    }
}
