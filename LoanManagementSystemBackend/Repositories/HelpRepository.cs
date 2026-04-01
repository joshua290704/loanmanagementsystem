using Microsoft.EntityFrameworkCore;
using LoanManagementSystemBackend.Data;
using LoanManagementSystemBackend.Models;
using LoanManagementSystemBackend.Repositories;

namespace LoanManagementSystemBackend.Repositories
{
    public class HelpRepository : IHelpRepository
    {
        private readonly LoanDbContext _context;

        public HelpRepository(LoanDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Help>> GetAllAsync()
        {
            return await _context.Helps.ToListAsync();
        }

        public async Task<Help> GetByIdAsync(int id)
        {
            return await _context.Helps.FindAsync(id);
        }

        public async Task<Help> CreateAsync(Help help)
        {
            _context.Helps.Add(help);
            await _context.SaveChangesAsync();
            return help;
        }

        public async Task<Help> UpdateAsync(Help help)
        {
            _context.Helps.Update(help);
            await _context.SaveChangesAsync();
            return help;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var help = await _context.Helps.FindAsync(id);
            if (help == null) return false;
            _context.Helps.Remove(help);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Help>> GetByTypeAsync(string type)
        {
            return await _context.Helps.Where(h => h.Type == type).ToListAsync();
        }
    }
}
