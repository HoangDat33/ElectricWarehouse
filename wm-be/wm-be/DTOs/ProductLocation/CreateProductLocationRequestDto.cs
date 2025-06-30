namespace wm_be.DTOs.ProductLocation
{
    public class CreateProductLocationRequestDto
    {
        public Guid ProductId { get; set; }
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; } 
    }
}
