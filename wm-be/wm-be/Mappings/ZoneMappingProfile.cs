using AutoMapper;
using wm_be.Databases.Models;
using wm_be.DTOs.Zone;

namespace wm_be.Mappings;

public class ZoneMappingProfile : Profile
{
    public ZoneMappingProfile()
    {
        //Create
        CreateMap<CreateZoneRequestDto, Zone>();

        //Update
        CreateMap<UpdateZoneRequestDto, Zone>();

        //Read
        CreateMap<Zone, ZoneDto>();
    }
}
