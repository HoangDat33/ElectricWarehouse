using wm_be.Databases.Models;
using wm_be.DTOs.Product;

namespace wm_be.Mappings
{
    public static class ProductMapper
    {
        public static Product ToProductFromCreatDto(this CreateProductRequestDto productDto)
        {
            return new Product
            {
                Name = productDto.Name,
                CategoryId = productDto.CategoryId,
                TempMin = productDto.TempMin,
                TempMax = productDto.TempMax,
                Image = productDto.Image
            };
        }
    }
}
