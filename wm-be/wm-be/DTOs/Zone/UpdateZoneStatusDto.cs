using static wm_be.Databases.Models.Enums;

namespace wm_be.DTOs.Zone
{
    public class UpdateZoneStatusDto
    {
        public RecordStatus Status { get; set; }
    }
}
