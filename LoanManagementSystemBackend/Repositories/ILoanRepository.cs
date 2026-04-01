using LoanManagementSystemBackend.Models;
using LoanManagementSystemBackend.ViewModels;

namespace LoanManagementSystemBackend.Repositories
{
    public interface ILoanRepository
    {
        Task<Loan?> GetByIdAsync(int id);
        Task<IEnumerable<Loan>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<Loan>> GetAllAsync();
        Task<Loan> CreateAsync(Loan loan);
        Task<Loan> UpdateAsync(Loan loan);
        Task<IEnumerable<Loan>> GetAssignedToOfficerAsync(int officerId);
        Task<DashboardStatsViewModel> GetDashboardStatsAsync();
    }
}
