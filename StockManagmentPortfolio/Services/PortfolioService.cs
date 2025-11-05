using StockManagmentPortfolio.Models;
using StockManagmentPortfolio.Repositories;

namespace StockManagmentPortfolio.Services
{
    public class PortfolioService
    {

        private readonly IUserHoldingsRepository _userHoldingsRepository;
        private readonly IStockRepository _stockRepository;

        public PortfolioService(IUserHoldingsRepository userHoldingsRepository, IStockRepository stockRepository)
        {
            _userHoldingsRepository = userHoldingsRepository;
            _stockRepository = stockRepository;
        }

        public async Task<IEnumerable<UserHolding>> GetPortfolioAsync(int userId)
        {
            return await _userHoldingsRepository.GetByUserIdAsync(userId);
        }

        public async Task<UserHolding> AddHoldingAsync(int userId, int stockId, int quantity, decimal purchasePrice)
        {
            var stock = await _stockRepository.GetByIdAsync(stockId);
            if (stock == null)
            {
                throw new Exception("Stock not found");
            }

            var holding = new UserHolding
            {
                UserId = userId,
                StockId = stockId,
                Quantity = quantity,
                PurchasePrice = purchasePrice,
                PurchaseDate = DateTime.Today
            };

            await _userHoldingsRepository.AddAsync(holding);
            await _userHoldingsRepository.SaveChangesAsync();

            return holding;
        }

        public async Task<UserHolding> UpdateHoldingAsync(int holdingId, int quantity, decimal purchasePrice)
        {
            var holding = await _userHoldingsRepository.GetByIdAsync(holdingId);
            if (holding == null)
            {
                throw new Exception("Holding not found");
            }

            holding.Quantity = quantity;
            holding.PurchasePrice = purchasePrice;

            await _userHoldingsRepository.UpdateAsync(holding);
            await _userHoldingsRepository.SaveChangesAsync();

            return holding;
        }

        public async Task<bool> DeleteHoldingAsync(int holdingId)
        {
            var holding = await _userHoldingsRepository.GetByIdAsync(holdingId);
            if (holding == null)
            {
                throw new Exception("Holding not found");
            }

            await _userHoldingsRepository.DeleteAsync(holdingId);
            return await _userHoldingsRepository.SaveChangesAsync();
        }
    }
}
