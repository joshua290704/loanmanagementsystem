using LoanManagementSystemBackend.Models;

namespace LoanManagementSystemBackend.ViewModels
{
    public class DashboardStatsViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalLoans { get; set; }
        public int PendingLoans { get; set; }
        public int PendingApprovals { get; set; }
        public int ApprovedLoans { get; set; }
        public int RejectedLoans { get; set; }
    }
}
