using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace LibraryManagementSystem.Models
{
    public class LibraryProfile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Library Name")]
        public string Name { get; set; }

        public string Location { get; set; }

        [Display(Name = "Operating Hours")]
        public string Hours { get; set; }

        [Display(Name = "Contact Details")]
        public string ContactDetails { get; set; }

        [Display(Name = "Max Loan Days")]
        [Range(1, 60)]
        public int MaxLoanDays { get; set; } = 14;

        [Display(Name = "Max Borrowable Items")]
        [Range(1, 20)]
        public int MaxBorrowableItems { get; set; } = 5;

        [Range(0, 100)]
        [Display(Name = "Fine Per Day")]
        public decimal FinePerDay { get; set; } = 1.00m;
    }
}