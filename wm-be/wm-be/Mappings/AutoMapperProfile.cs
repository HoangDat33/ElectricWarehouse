using AutoMapper;
using wm_be.Databases.Models;
using wm_be.DTOs.Category;

namespace wm_be.Mappings
{
    public class AutoMapperProfile: Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryRequestDto, Category>();
        }
    }
}
