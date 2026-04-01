using Microsoft.EntityFrameworkCore;
using LoanManagementSystemBackend.Data;
using LoanManagementSystemBackend.Models;
using LoanManagementSystemBackend.Repositories;

namespace LoanManagementSystemBackend.Repositories
{
    public class FeedbackQuestionRepository : IFeedbackQuestionRepository
    {
        private readonly LoanDbContext _context;

        public FeedbackQuestionRepository(LoanDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FeedbackQuestion>> GetAllAsync()
        {
            return await _context.FeedbackQuestions.OrderBy(q => q.Order).ToListAsync();
        }

        public async Task<FeedbackQuestion?> GetByIdAsync(int id)
        {
            return await _context.FeedbackQuestions.FindAsync(id);
        }

        public async Task<FeedbackQuestion> CreateAsync(FeedbackQuestion question)
        {
            _context.FeedbackQuestions.Add(question);
            await _context.SaveChangesAsync();
            return question;
        }

        public async Task<FeedbackQuestion> UpdateAsync(FeedbackQuestion question)
        {
            _context.FeedbackQuestions.Update(question);
            await _context.SaveChangesAsync();
            return question;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var question = await _context.FeedbackQuestions.FindAsync(id);
            if (question == null) return false;
            _context.FeedbackQuestions.Remove(question);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
