using LoanManagementSystemBackend.Models;

namespace LoanManagementSystemBackend.Repositories
{
    public interface IFeedbackQuestionRepository
    {
        Task<IEnumerable<FeedbackQuestion>> GetAllAsync();
        Task<FeedbackQuestion?> GetByIdAsync(int id);
        Task<FeedbackQuestion> CreateAsync(FeedbackQuestion question);
        Task<FeedbackQuestion> UpdateAsync(FeedbackQuestion question);
        Task<bool> DeleteAsync(int id);
    }
}
