namespace wm_be.Databases.Models
{
    public class Enums
    {
        public enum RecordStatus
        {
            Active,
            Inactive
        }

        public enum UserStatus
        {
            Active,
            Inactive
        }

        public enum UserRole
        {
            Admin,
            WarehouseManager,
            WarehouseStaff
        }

        public enum TransferStatus
        {
            Pending,
            Approved,
            Rejected
        }
    }
}
