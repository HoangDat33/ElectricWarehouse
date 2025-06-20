using System;
using System.ComponentModel.DataAnnotations;

namespace wm_be.DTOs.Zone;

public class UpdateZoneRequestDto
{
    [Required]
    public required string Name { get; set; }

    [Required]
    public required string Description { get; set; }

    [Required]
    public double Capacity { get; set; }
}
