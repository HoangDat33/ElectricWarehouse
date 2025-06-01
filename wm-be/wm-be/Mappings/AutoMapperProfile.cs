using AutoMapper;
using wm_be.DTOs.Users;
using wm_be.Databases.Models;

namespace wm_be.Mappings;
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();
        CreateMap<User, UserDto>();
        CreateMap<User, UserResp>();
    }
}
