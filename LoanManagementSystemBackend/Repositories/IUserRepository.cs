using LoanManagementSystemBackend.Models;

namespace LoanManagementSystemBackend.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int id);
        Task<User> CreateAsync(User user);
        Task<User> UpdateAsync(User user);
        Task<IEnumerable<User>> GetAllAsync();
        Task<bool> ApproveUserAsync(int id, bool approved);
        Task<bool> EnableUserAsync(int id, bool enabled);
        Task<IEnumerable<User>> GetOfficersAsync();
        Task<IEnumerable<User>> GetCustomersAsync();
    }
}
