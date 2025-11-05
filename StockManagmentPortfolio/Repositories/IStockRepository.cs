using StockManagmentPortfolio.Models;

namespace StockManagmentPortfolio.Repositories
{
    public interface IStockRepository
    {

        Task<Stock?> GetByIdAsync(int id);
        Task<IEnumerable<Stock>> GetAllAsync();
        Task<IEnumerable<Stock>> GetBySectorAsync(string sector);

        Task AddAsync(Stock stock);
        Task UpdateAsync(Stock stock);
        Task DeleteAsync(int id);

        Task<bool> SaveChangesAsync();
    }
}
