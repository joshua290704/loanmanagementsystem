using Microsoft.EntityFrameworkCore;
using LoanManagementSystemBackend.Data;
using LoanManagementSystemBackend.Models;
using LoanManagementSystemBackend.Repositories;

namespace LoanManagementSystemBackend.Repositories
{
    public class VerificationRepository : IVerificationRepository
    {
        private readonly LoanDbContext _context;

        public VerificationRepository(LoanDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Verification>> GetAllAsync()
        {
            return await _context.Verifications
                .Include(v => v.Loan).ThenInclude(l => l.Customer)
                .Include(v => v.Officer)
                .ToListAsync();
        }

        public async Task<Verification?> GetByIdAsync(int id)
        {
            return await _context.Verifications
                .Include(v => v.Loan)
                .Include(v => v.Officer)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<Verification> CreateAsync(Verification verification)
        {
            _context.Verifications.Add(verification);
            await _context.SaveChangesAsync();
            return verification;
        }

        public async Task<Verification> UpdateAsync(Verification verification)
        {
            _context.Verifications.Update(verification);
            await _context.SaveChangesAsync();
            return verification;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var verification = await _context.Verifications.FindAsync(id);
            if (verification == null) return false;
            _context.Verifications.Remove(verification);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Verification>> GetByLoanIdAsync(int loanId)
        {
            return await _context.Verifications.Where(v => v.LoanId == loanId).ToListAsync();
        }

        public async Task<IEnumerable<Verification>> GetByOfficerIdAsync(int officerId)
        {
            return await _context.Verifications.Where(v => v.OfficerId == officerId).ToListAsync();
        }
    }
}
