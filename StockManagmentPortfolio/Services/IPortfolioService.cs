using StockManagmentPortfolio.Models;

namespace StockManagmentPortfolio.Services
{
    public interface IPortfolioService
    {

        Task<IEnumerable<UserHolding>> GetPortfolioAsync(int userId);
        Task<UserHolding> AddHoldingAsync(int userId, int stockId, int quantity, decimal purchasePrice);
        Task<UserHolding> UpdateHoldingAsync(int holdingId, int quantity, decimal purchasePrice);
        Task<bool> DeleteHoldingAsync(int holdingId);
    }
}
