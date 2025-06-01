using System;

namespace wm_be.DTOs.Warehouse;

public class CreateWarehouseRequestDto
{
    public required string Name { get; set; }
    public required string Address { get; set; }
    public required double TotalCapacity { get; set; }
    public required double CurrentCapacity { get; set; }
    public required Guid ManageById { get; set; }
}
