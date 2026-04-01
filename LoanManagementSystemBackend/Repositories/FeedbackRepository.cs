using Microsoft.EntityFrameworkCore;
using LoanManagementSystemBackend.Data;
using LoanManagementSystemBackend.Models;
using LoanManagementSystemBackend.Repositories;

namespace LoanManagementSystemBackend.Repositories
{
    public class FeedbackRepository : IFeedbackRepository
    {
        private readonly LoanDbContext _context;

        public FeedbackRepository(LoanDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Feedback>> GetAllAsync()
        {
            return await _context.Feedbacks.Include(f => f.User).ToListAsync();
        }

        public async Task<Feedback> CreateAsync(Feedback feedback)
        {
            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();
            return feedback;
        }

        public async Task<Feedback?> GetByIdAsync(int id)
        {
            return await _context.Feedbacks.Include(f => f.User).FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<Feedback> UpdateAsync(Feedback feedback)
        {
            _context.Feedbacks.Update(feedback);
            await _context.SaveChangesAsync();
            return feedback;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback == null) return false;
            _context.Feedbacks.Remove(feedback);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Feedback>> GetByUserIdAsync(int userId)
        {
            return await _context.Feedbacks.Where(f => f.UserId == userId).ToListAsync();
        }

        public async Task<IEnumerable<Feedback>> GetFeedbackQuestionsAsync()
        {
            // Placeholder for questions - extend model later
            return new List<Feedback>();
        }
    }
}
