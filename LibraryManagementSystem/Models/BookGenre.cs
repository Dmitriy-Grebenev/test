using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class BookGenre
    {
        [Key, Column(Order = 0)] public int BookId { get; set; }
        [Key, Column(Order = 1)] public int GenreId { get; set; }

        [ForeignKey("BookId")] public virtual Book Book { get; set; }
        [ForeignKey("GenreId")] public virtual Genre Genre { get; set; }
    }
}