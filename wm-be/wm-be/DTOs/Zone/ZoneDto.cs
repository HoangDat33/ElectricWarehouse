using System;
using System.ComponentModel.DataAnnotations;
using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.Zone;

public class ZoneDto
{
	[Key]
	public Guid Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public double Capacity { get; set; }
	public double OccupiedCapacity { get; set; }
	public RecordStatus Status { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }
}