using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    // View model for reservation pages. Actual saved reservation data is stored in BorrowRecord with Status = "Reserved".
    public class Reservation
    {
        public int Id { get; set; }
        public string BookTitle { get; set; }
        public string MemberEmail { get; set; }

        [Display(Name = "Reservation Date")]
        public DateTime ReservationDate { get; set; }

        public string Status { get; set; }
    }
}
