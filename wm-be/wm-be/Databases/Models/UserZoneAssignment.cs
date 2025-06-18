using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    [Table("UserZoneAssignments")]
    public class UserZoneAssignment
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; } // Foreign key to User
        public Guid ZoneId { get; set; } // Foreign key to Zone
        [ForeignKey("UserId")]
        public User User { get; set; } // Navigation property to User
        [ForeignKey("ZoneId")]
        public Zone Zone { get; set; } // Navigation property to Zone
        public DateTime StartDate { get; set; } // Ngày bắt đầu phân công
        public DateTime EndDate { get; set; } // Ngày kết thúc phân công
        public bool IsActive { get; set; } = true; // Trạng thái phân công (còn hiệu lực hay không)
        public String Note { get; set; } // Ghi chú về phân công
        public Guid AssignedById { get; set; } // ID người phân công
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
