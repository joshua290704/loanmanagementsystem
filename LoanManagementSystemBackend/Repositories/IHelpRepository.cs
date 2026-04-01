using LoanManagementSystemBackend.Models;

namespace LoanManagementSystemBackend.Repositories
{
    public interface IHelpRepository
    {
        Task<IEnumerable<Help>> GetAllAsync();
        Task<Help> GetByIdAsync(int id);
        Task<Help> CreateAsync(Help help);
        Task<Help> UpdateAsync(Help help);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Help>> GetByTypeAsync(string type);
    }
}
