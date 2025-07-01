using AutoMapper;
using wm_be.Databases.Models;
using wm_be.DTOs.Category;
using wm_be.DTOs.InboundOrder;
using wm_be.DTOs.OutboundOrder;
using wm_be.DTOs.Product;
using wm_be.DTOs.ProductLocation;

namespace wm_be.Mappings
{
    public class AutoMapperProfile: Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryRequestDto, Category>();
            CreateMap<CategoryDto, Category>();
            CreateMap<UpdateCategoryRequestDto, Category>();
            CreateMap<CreateCategoryRequestDto, Category>();

            CreateMap<CreateProductRequestDto, Product>();
            CreateMap<Product, ProductDto>();
            CreateMap<ProductDto, Product>();
            CreateMap<UpdateProductRequestDto, Product>();
            CreateMap<CreateProductRequestDto, Product>();

            CreateMap<ProductLocation, ProductLocationDto>();
            CreateMap<ProductLocationDto, ProductLocation>();
            CreateMap<UpdateProductLocationRequestDto, ProductLocation>();
            CreateMap<CreateProductLocationRequestDto, ProductLocation>();

            CreateMap<InboundOrder, InboundOrderDto>();
            CreateMap<InboundOrderItem, InboundOrderItemDto>()
                .ForMember(dest => dest.Product, opt => opt.MapFrom(src => src.ProductJsonDeSerialize));
            CreateMap<OutboundOrder, OutboundOrderDto>();
            CreateMap<OutboundOrderItem, OutboundOrderItemDto>()
                .ForMember(dest => dest.Product, opt => opt.MapFrom(src => src.ProductJsonDeSerialize));
        }
    }
}
