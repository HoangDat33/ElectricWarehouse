using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wm_be.Databases.Models
{
    [Table("UserRoles")]
    public class UserRole
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; } // Foreign key to User
        public Guid RoleId { get; set; } // Foreign key to Role
        [ForeignKey("UserId")]
        public User User { get; set; } // Navigation property to User
        [ForeignKey("RoleId")]
        public Role Role { get; set; } // Navigation property to Role
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; } // nullable, used for soft delete
    }
}
