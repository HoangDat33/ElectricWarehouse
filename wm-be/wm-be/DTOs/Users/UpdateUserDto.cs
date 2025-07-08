namespace wm_be.DTOs.Users
{
    public class UpdateUserDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Guid Role { get; set; }
        public Boolean IsActive { get; set; }
        public List<Guid> ZoneId { get; set; }
    }
}
