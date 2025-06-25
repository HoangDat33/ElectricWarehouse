namespace wm_be.DTOs.Roles
{
    public class GetListRoleReqDto
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public string? SortBy { get; set; } = "CreatedAt";
        public string? SortDirection { get; set; } = "DESC";
    }
}
