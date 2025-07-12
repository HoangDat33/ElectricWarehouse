using System;
using System.ComponentModel.DataAnnotations;
using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.Zone;

public class CreateZoneRequestDto
{
    [Required]
    public required string Name { get; set; }

    [Required]
    public required string Description { get; set; }

    [Required]
    public double Capacity { get; set; }

    [Required]
    public RecordStatus Status { get; set; }
}
