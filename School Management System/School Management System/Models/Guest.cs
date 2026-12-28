using System.ComponentModel.DataAnnotations;

namespace School_Management_System.Models
{
    public class Guest
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        public ICollection<Staff> Staffs = new List<Staff>();
        public Room? Room { get; set; }

    }
}
