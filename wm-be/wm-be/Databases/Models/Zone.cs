using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases.Models
{
    [Table("Zones")]
    public class Zone : BaseEntity
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Description { get; set; }
        public double Capacity { get; set; }
        public double OccupiedCapacity { get; set; }
        public RecordStatus Status { get; set; }
    }
}
