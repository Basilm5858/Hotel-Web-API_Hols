using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace School_Management_System.Models
{
    [Index(nameof(RoomNumber), IsUnique = true)]
    public class Room
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string RoomNumber { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty;
        public Guest? Guest { get; set; }
        [ForeignKey(nameof(Guest))]
        public int? GuestId { get; set; }
    }
}
