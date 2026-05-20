using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Role
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Role name is required")]
        public string Name { get; set; }
    }
}
