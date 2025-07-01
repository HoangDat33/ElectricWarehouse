namespace wm_be.DTOs.ProductLocation
{
    public class UpdateProductLocationRequestDto
    {
        public Guid Id { get; set; } // Mã vị trí sản phẩm
        public Guid ProductId { get; set; }
        public Guid ZoneId { get; set; }
        public int Quantity { get; set; }
    }
}
