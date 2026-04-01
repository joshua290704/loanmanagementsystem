using Microsoft.EntityFrameworkCore;
using LoanManagementSystemBackend.Data;
using LoanManagementSystemBackend.Models;
using LoanManagementSystemBackend.Repositories;

namespace LoanManagementSystemBackend.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LoanDbContext _context;

        public UserRepository(LoanDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> CreateAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<bool> ApproveUserAsync(int id, bool approved)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;
            user.IsApproved = approved;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EnableUserAsync(int id, bool enabled)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;
            user.IsEnabled = enabled;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<User>> GetOfficersAsync()
        {
            return await _context.Users.Where(u => u.Role == "Officer").ToListAsync();
        }

        public async Task<IEnumerable<User>> GetCustomersAsync()
        {
            return await _context.Users.Where(u => u.Role == "Customer").ToListAsync();
        }
    }
}
