using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        [Key] public int Id { get; set; }

        [Required(ErrorMessage = "title is required")]
        [StringLength(100)]
        [Display(Name = "Book Title")]
        public string Title { get; set; }

        [Required]
        [StringLength(100)]
        public string Author { get; set; }

        [StringLength(20)]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; }

        [StringLength(50)]
        public string Genre { get; set; }

        [StringLength(500)]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [Display(Name = "Cover")]
        public string ImageUrl { get; set; }

        [Range(0, 5)]
        [Display(Name = "Rating")]
        public double AverageRating { get; set; }

        [Display(Name = "Available")]
        public bool IsAvailable { get; set; } = true;

        [DataType(DataType.Date)]
        [Display(Name = "Added")]
        public DateTime DateAdded { get; set; } = DateTime.Now;

        [Display(Name = "Times Borrowed")]
        public int BorrowCount { get; set; } = 0;

        public virtual ICollection<BorrowRecord> BorrowRecords { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; }
        public virtual ICollection<BookAuthor> BookAuthors { get; set; }
        public virtual ICollection<BookGenre> BookGenres { get; set; }
    }
}