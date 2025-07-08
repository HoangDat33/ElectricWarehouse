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
        public Guid UserId { get; set; }
        public Guid ZoneId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        [ForeignKey("ZoneId")]
        public Zone Zone { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Note { get; set; }
        public Guid AssignedById { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
