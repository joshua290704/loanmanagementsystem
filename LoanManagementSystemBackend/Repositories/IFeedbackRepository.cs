using LoanManagementSystemBackend.Models;

namespace LoanManagementSystemBackend.Repositories
{
    public interface IFeedbackRepository
    {
        Task<IEnumerable<Feedback>> GetAllAsync();
        Task<Feedback> CreateAsync(Feedback feedback);
        Task<Feedback?> GetByIdAsync(int id);
        Task<Feedback> UpdateAsync(Feedback feedback);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Feedback>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Feedback>> GetFeedbackQuestionsAsync(); // For customer questions
    }
}
