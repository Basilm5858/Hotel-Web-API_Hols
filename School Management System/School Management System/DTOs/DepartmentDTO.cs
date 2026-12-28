using System.ComponentModel.DataAnnotations;

namespace School_Management_System.DTOs
{
    public class CreateDepartmentDTO
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
    }
}
