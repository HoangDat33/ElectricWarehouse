using AutoMapper;
using wm_be.Databases.Models;
using wm_be.DTOs.Users;
using wm_be.DTOs.Warehouse;

namespace wm_be.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();
        CreateMap<User, UserDto>();
        CreateMap<User, UserResp>();

        CreateMap<CreateWarehouseRequestDto, Warehouse>();
        CreateMap<UpdateWarehouseRequestDto, Warehouse>();
        CreateMap<Warehouse, ListWarehouseResponseDto>();
        CreateMap<Warehouse, DetailWarehouseResponseDto>();
    }
}
