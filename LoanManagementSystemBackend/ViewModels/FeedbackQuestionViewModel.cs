namespace LoanManagementSystemBackend.ViewModels
{
    public class FeedbackQuestionViewModel
    {
        public string QuestionText { get; set; } = string.Empty;
        public int Order { get; set; } = 0;
        public bool IsActive { get; set; } = true;
    }
}
