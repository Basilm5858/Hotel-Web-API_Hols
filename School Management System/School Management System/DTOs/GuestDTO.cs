using School_Management_System.Models;
using System.ComponentModel.DataAnnotations;

namespace School_Management_System.DTOs
{
    public class CreateGuestDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
    public class UpdateGuestDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
    public class GuestDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        public ICollection<StaffDTO> Staffs { get; set; } = new List<StaffDTO>();
        public RoomDTOInfo Room { get; set; } = new();
    }
    public class RoomDTOInfo()
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string RoomNumber { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty;
    }
}
