using Microsoft.EntityFrameworkCore;
using LoanManagementSystemBackend.Data;
using LoanManagementSystemBackend.Models;
using LoanManagementSystemBackend.Repositories;
using LoanManagementSystemBackend.ViewModels;

namespace LoanManagementSystemBackend.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly LoanDbContext _context;

        public LoanRepository(LoanDbContext context)
        {
            _context = context;
        }

        public async Task<Loan?> GetByIdAsync(int id)
        {
            return await _context.Loans
                .Include(l => l.Customer)
                .Include(l => l.AssignedOfficer)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<Loan>> GetByCustomerIdAsync(int customerId)
        {
            return await _context.Loans
                .Where(l => l.CustomerId == customerId)
                .Include(l => l.AssignedOfficer)
                .ToListAsync();
        }

        public async Task<IEnumerable<Loan>> GetAllAsync()
        {
            return await _context.Loans
                .Include(l => l.Customer)
                .Include(l => l.AssignedOfficer)
                .ToListAsync();
        }

        public async Task<Loan> CreateAsync(Loan loan)
        {
            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();
            return loan;
        }

        public async Task<Loan> UpdateAsync(Loan loan)
        {
            _context.Loans.Update(loan);
            await _context.SaveChangesAsync();
            return loan;
        }

        public async Task<IEnumerable<Loan>> GetAssignedToOfficerAsync(int officerId)
        {
            return await _context.Loans
                .Where(l => l.AssignedOfficerId == officerId)
                .Include(l => l.Customer)
                .ToListAsync();
        }

        public async Task<DashboardStatsViewModel> GetDashboardStatsAsync()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalLoans = await _context.Loans.CountAsync();
            var pendingLoans = await _context.Loans.CountAsync(l => l.Status == LoanStatus.Pending);
            var pendingApprovals = await _context.Loans.CountAsync(l => l.Status == LoanStatus.Pending);
            var approvedLoans = await _context.Loans.CountAsync(l => l.Status == LoanStatus.Approved);
            var rejectedLoans = await _context.Loans.CountAsync(l => l.Status == LoanStatus.Rejected);

            return new DashboardStatsViewModel
            {
                TotalUsers = totalUsers,
                TotalLoans = totalLoans,
                PendingLoans = pendingLoans,
                ApprovedLoans = approvedLoans,
                RejectedLoans = rejectedLoans
            };
        }
    }
}
