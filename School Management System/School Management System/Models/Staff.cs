using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School_Management_System.Models
{
    public class Staff
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Phone]
        public string? Phone { get; set; } = string.Empty;
        public ICollection<Guest> Guests = new List<Guest>();
        public Department Department { get; set; }
        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }
    }
}
