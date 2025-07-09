using System.ComponentModel.DataAnnotations;

namespace wm_be.DTOs.Zone;

public class UpdateOccupiedCapacityDto
{
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "OccupiedCapacity must be greater than or equal to 0")]
    public double OccupiedCapacity { get; set; }
}
