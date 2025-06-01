namespace wm_be.DTOs.Suppliers;

public class UpdateSupplierDto
{
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }
    public string TaxCode { get; set; }
    public bool IsApproved { get; set; }
    public int Status { get; set; }
}
