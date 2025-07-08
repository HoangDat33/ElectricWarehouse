using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wm_be.Databases.Models
{
    [Table("ProductLocations")]
    public class ProductLocation
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ProductId { get; set; } // Foreign key to Product
        public Guid ZoneId { get; set; } // Foreign key to Zone
        [ForeignKey("ProductId")]
        public Product Product { get; set; }
        [ForeignKey("ZoneId")]
        public Zone Zone { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdateAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; }
    }
}
