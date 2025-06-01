namespace wm_be.DTOs.Customers;

public class UpdateCustomerDto
{
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
    public bool IsApproved { get; set; }
    public int Status { get; set; } // Map to enum RecordStatus
}
