using AutoMapper;
using wm_be.Databases.Models;
using wm_be.DTOs.Category;
using wm_be.DTOs.Product;

namespace wm_be.Mappings
{
    public class AutoMapperProfile: Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryRequestDto, Category>();

            CreateMap<CreateProductRequestDto, Product>();
            CreateMap<Product, ProductDto>();
            CreateMap<ProductDto, Product>();
        }
    }
}
