using wm_be.Databases.Models;

namespace wm_be.DTOs.Roles
{
    public class GetListRoleRespDto
    {
        public int Total { get; set; }          // Tổng số bản ghi
        public List<Role> Items { get; set; } = new(); // Danh sách role
    }
}
