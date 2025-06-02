using AutoMapper;
using wm_be.Databases.Models;
using wm_be.DTOs.Users;
using wm_be.DTOs.Warehouse;
using wm_be.DTOs.Customers;
using wm_be.DTOs.Suppliers;

namespace wm_be.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // ─── Users ─────────────────────────────────────────────────────────────
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();
        CreateMap<User, UserDto>();
        CreateMap<User, UserResp>();

        // ─── Warehouses ────────────────────────────────────────────────────────
        CreateMap<CreateWarehouseRequestDto, Warehouse>();
        CreateMap<UpdateWarehouseRequestDto, Warehouse>();
        CreateMap<Warehouse, ListWarehouseResponseDto>();
        CreateMap<Warehouse, DetailWarehouseResponseDto>();

        // ─── Customers ─────────────────────────────────────────────────────────
        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<UpdateCustomerDto, Customer>();
        CreateMap<Customer, CustomerDto>();

        // ─── Suppliers ─────────────────────────────────────────────────────────
        CreateMap<CreateSupplierDto, Supplier>();
        CreateMap<UpdateSupplierDto, Supplier>();
        CreateMap<Supplier, SupplierDto>();
    }
}
