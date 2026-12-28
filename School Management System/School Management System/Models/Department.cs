using System.ComponentModel.DataAnnotations;

namespace School_Management_System.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public ICollection<Staff> Staffs = new List<Staff>();
    }
}
