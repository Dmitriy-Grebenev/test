using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    // View model used for Student 3 borrowing and transaction pages.
    // Database storage is handled by BorrowRecord so the existing database keeps running.
    public class BorrowTransaction
    {
        public int Id { get; set; }
        public string BookTitle { get; set; }
        public string MemberEmail { get; set; }

        [Display(Name = "Borrow Date")]
        public DateTime BorrowDate { get; set; }

        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; }

        [Display(Name = "Return Date")]
        public DateTime? ReturnDate { get; set; }

        [Display(Name = "Fine Amount ($)")]
        public decimal FineAmount { get; set; }

        public string Status { get; set; }
    }
}
