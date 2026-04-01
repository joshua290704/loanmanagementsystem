using LoanManagementSystemBackend.Models;

namespace LoanManagementSystemBackend.Repositories
{
    public interface IVerificationRepository
    {
        Task<IEnumerable<Verification>> GetAllAsync();
        Task<Verification?> GetByIdAsync(int id);
        Task<Verification> CreateAsync(Verification verification);
        Task<Verification> UpdateAsync(Verification verification);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Verification>> GetByLoanIdAsync(int loanId);
        Task<IEnumerable<Verification>> GetByOfficerIdAsync(int officerId);
    }
}
