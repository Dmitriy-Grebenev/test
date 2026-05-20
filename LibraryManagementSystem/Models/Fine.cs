using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    // View model for displaying fines connected to overdue/returned borrowing records.
    public class Fine
    {
        public int Id { get; set; }
        public string BookTitle { get; set; }
        public string MemberEmail { get; set; }

        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; }

        [Display(Name = "Return Date")]
        public DateTime? ReturnDate { get; set; }

        [Display(Name = "Fine Amount ($)")]
        public decimal FineAmount { get; set; }

        public string Status { get; set; }
    }
}
