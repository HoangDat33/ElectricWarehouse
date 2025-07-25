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

        public enum TransferStatus
        {
            Pending,
            Approved,
            Rejected
        }
        public enum ProductStatus
        {
            Active,
            Inactive
        }
        public enum SupplierType
        {
            Manufacturer = 0,   // Nhà sản xuất
            Distributor = 1,    // Nhà phân phối
            Wholesaler = 2,     // Nhà bán buôn
            Retailer = 3,       // Nhà bán lẻ
            Importer = 4,       // Nhà nhập khẩu
            Exporter = 5,       // Nhà xuất khẩu
            ServiceProvider = 6 // Nhà cung cấp dịch vụ (vận chuyển, bảo trì, v.v.)
        }

        public enum CustomerType
        {
            Retail = 0,     // Khách hàng cá nhân
            Business = 1,       // Doanh nghiệp (B2B)
            Reseller = 2,       // Đại lý bán lẻ
            VIP = 3,            // Khách hàng VIP
            Government = 4,     // Tổ chức chính phủ / Nhà nước
            Internal = 5        // Khách nội bộ / dùng nội bộ
        }
    }
}
