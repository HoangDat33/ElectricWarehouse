using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.Customers;

public class UpdateCustomerDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }
    public string ContactPerson { get; set; }
    public string TaxCode { get; set; }
    public string PersonCode { get; set; }
    public CustomerType CustomerType { get; set; }
    public RecordStatus Status { get; set; }
    public string Note { get; set; }
}
