namespace wm_be.Constants
{
    public enum OrderStatus
    {
        Pending,  // Đang chờ xử lý
        Received, // Đã nhận hàng
        Completed, // Đơn hàng hoàn tất
        Canceled // Đơn hàng bị hủy
    }
}
