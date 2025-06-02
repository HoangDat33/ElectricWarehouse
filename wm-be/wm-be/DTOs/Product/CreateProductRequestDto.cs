namespace wm_be.DTOs.Product
{
    public class CreateProductRequestDto
    {
        public string Name { get; set; }
        public Guid CategoryId { get; set; }
        public double TempMin { get; set; }
        public double TempMax { get; set; }
        public string Image { get; set; }
    }
}
