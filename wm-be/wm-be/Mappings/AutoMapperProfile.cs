using AutoMapper;
using wm_be.DTOs.Users;
using wm_be.DTOs.Customers;
using wm_be.DTOs.Suppliers;
using wm_be.Databases.Models;

namespace wm_be.Mappings;
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // Users
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();
        CreateMap<User, UserDto>();
        CreateMap<User, UserResp>();

        // Customers
        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<UpdateCustomerDto, Customer>();
        CreateMap<Customer, CustomerDto>();

        // Suppliers
        CreateMap<CreateSupplierDto, Supplier>();
        CreateMap<UpdateSupplierDto, Supplier>();
        CreateMap<Supplier, SupplierDto>();
    }
}
