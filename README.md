# 📦 Warehouse Management System (WMS)

Hệ thống Quản lý Kho đơn giản và hiện đại, sử dụng ASP.NET Core + Entity Framework Core (Code-First) để mô phỏng nghiệp vụ quản lý kho thực phẩm: nhập hàng, xuất hàng, tồn kho, điều chuyển nội bộ, lịch sử sản phẩm hết hạn, v.v.

---

## 🚀 Công nghệ sử dụng

- ASP.NET Core Web API (.NET 8)
- Entity Framework Core (Code-First)
- SQL Server
- Swagger UI
- LINQ, AutoMapper, Dependency Injection

---

## 📂 Cấu trúc hệ thống

- `Models/`: Chứa toàn bộ các class ánh xạ bảng dữ liệu (DbSet).
- `DbContext/`: DbContext chính (`WarehouseManagementDbContext`) + cấu hình seed data.
- `SeedData/`: Dữ liệu mẫu chuẩn hóa (15 bảng, mỗi bảng 5–10 dòng dữ liệu).
- `Migrations/`: Tự động sinh ra bởi EF Core để tạo CSDL.

---

## 🧪 Các bảng chính

| Bảng | Mô tả |
|------|-------|
| Users | Nhân sự (quản lý, nhân viên) |
| Warehouses | Kho vật lý |
| Zones | Khu vực bên trong kho |
| Categories | Danh mục sản phẩm |
| Products | Sản phẩm hàng hóa |
| Items | Item cụ thể (có hạn sử dụng) |
| ZoneItems | Hàng hóa nằm ở khu nào |
| Suppliers | Nhà cung cấp |
| Customers | Khách hàng |
| InboundOrders | Phiếu nhập hàng |
| InboundOrderItems | Chi tiết hàng nhập |
| OutboundOrders | Phiếu xuất hàng |
| OutboundOrderItems | Chi tiết hàng xuất |
| InternalTransfers | Phiếu điều chuyển |
| ExpiredItemHistories | Lịch sử kiểm kê hàng hết hạn |

---

## 🔧 Cài đặt & chạy thử

1. **Clone project:**

```bash
git clone https://github.com/your-name/warehouse-management.git
cd warehouse-management
