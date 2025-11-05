using StockManagmentPortfolio.Models;
using StockManagmentPortfolio.Repositories;

namespace StockManagmentPortfolio.Services
{
    public class StockPriceService : IStockPriceService
    {
        private readonly IStockPriceRepository _stockPriceRepository;

        public StockPriceService(IStockPriceRepository stockPriceRepository)
        {
            _stockPriceRepository = stockPriceRepository;
        }

        public async Task<IEnumerable<StockPrice>> GetPricesByStockIdAsync(int stockId)
        {
            return await _stockPriceRepository.GetByStockIdAsync(stockId);
        }

        public async Task<IEnumerable<StockPrice>> GetPricesByDateRangeAsync(int stockId, DateTime startDate, DateTime endDate)
        {
            return await _stockPriceRepository.GetByDateRangeAsync(stockId, startDate, endDate);
        }
    }
}
