namespace wm_be.DTOs.UserZoneAssignment
{
    public class ZoneAssignmentDto
    {
        public Guid UserId { get; set; }
        public Guid ZoneId { get; set; }
        public Int64 StartDate { get; set; }
        public Int64 EndDate { get; set; }
        public bool IsActive { get; set; }
        public string Note { get; set; }
        public Guid AssignedById { get; set; }
    }
}
