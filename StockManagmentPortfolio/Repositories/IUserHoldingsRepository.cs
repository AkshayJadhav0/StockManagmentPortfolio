using StockManagmentPortfolio.Models;

namespace StockManagmentPortfolio.Repositories
{
    public interface IUserHoldingsRepository
    {

        Task<UserHolding?> GetByIdAsync(int holdingId);
        Task<IEnumerable<UserHolding>> GetByUserIdAsync(int userId);

        Task AddAsync(UserHolding holding);
        Task UpdateAsync(UserHolding holding);
        Task DeleteAsync(int holdingId);

        Task<bool> SaveChangesAsync();
    }
}
