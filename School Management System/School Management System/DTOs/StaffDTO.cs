using System.ComponentModel.DataAnnotations;

namespace School_Management_System.DTOs
{
    public class CreateStaffDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Phone]
        public string? Phone { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
    }
    public class StaffDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty; 
    }
}
