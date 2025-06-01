using System;

namespace wm_be.DTOs.Warehouse;

public class ListWarehouseRequestDto
{
    public Guid? Id { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? TotalCapacityFrom { get; set; }
    public string? TotalCapacityTo { get; set; }
    public string? CurrentCapacityFrom { get; set; }
    public string? CurrentCapacityTo { get; set; }
    public Guid? ManageById { get; set; }
    public string? Status { get; set; }
    public int? Page { get; set; } = 1;
    public int? Limit { get; set; } = 10;
}
