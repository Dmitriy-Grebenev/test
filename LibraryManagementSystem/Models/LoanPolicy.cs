using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    // View model for borrowing policy used by Student 3 transaction logic.
    public class LoanPolicy
    {
        [Display(Name = "Loan Duration (Days)")]
        public int LoanDurationDays { get; set; }

        [Display(Name = "Renewal Limit")]
        public int RenewalLimit { get; set; }

        [Display(Name = "Overdue Penalty Per Day ($)")]
        public decimal OverduePenaltyPerDay { get; set; }

        [Display(Name = "Maximum Borrowable Items")]
        public int MaximumBorrowableItems { get; set; }
    }
}
