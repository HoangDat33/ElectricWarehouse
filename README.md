# 📦 Warehouse Management System (WMS)

Hệ thống Quản lý Kho hiện đại, đơn giản, sử dụng **ASP.NET Core 8** và **Entity Framework Core (Code-First)** để mô phỏng quy trình nghiệp vụ quản lý kho: nhập kho, xuất kho, tồn kho, điều chuyển nội bộ, lịch sử hàng hết hạn và quản lý người dùng.

---

## 🚀 Công nghệ sử dụng

- **ASP.NET Core Web API (.NET 8)**
- **Entity Framework Core**
- **SQL Server**
- **AutoMapper** – Chuyển đổi giữa DTO và Entity
- **FluentValidation** – Kiểm tra dữ liệu đầu vào
- **Swagger UI** – Kiểm thử API trực tiếp
- **JWT Authentication** – Xác thực người dùng
- **Dependency Injection** – Quản lý các tầng logic

---

## 📁 Cấu trúc thư mục

| Thư mục | Mô tả |
|--------|-------|
| `Configurations/` | Cấu hình hệ thống: JWT, Swagger, AutoMapper... |
| `Controllers/` | Chứa các API endpoint – tiếp nhận request từ client |
| `DTOs/` | Các lớp Data Transfer Object để gửi/nhận dữ liệu |
| `Databases/` | DbContext và các entity ánh xạ với bảng dữ liệu |
| `Mappings/` | Cấu hình AutoMapper giữa Entity ↔ DTO |
| `Middlewares/` | Xử lý toàn cục, ví dụ như `GlobalExceptionMiddleware` |
| `Migrations/` | EF Core migrations – lịch sử thay đổi CSDL |
| `Repositories/` | Tầng truy vấn dữ liệu (interface + implementation) |
| `Services/` | Tầng xử lý nghiệp vụ logic (business logic) |
| `Validators/` | Kiểm tra đầu vào bằng FluentValidation |

---

## 🧪 Các bảng dữ liệu chính

| Bảng | Mô tả |
|------|-------|
| `Users` | Quản lý người dùng (admin, nhân viên, v.v.) |
| `Warehouses` | Kho vật lý |
| `Zones` | Khu vực trong kho |
| `Categories` | Danh mục sản phẩm |
| `Products` | Thông tin sản phẩm |
| `Items` | Các đơn vị sản phẩm cụ thể có hạn sử dụng |
| `ZoneItems` | Quản lý hàng hóa đang nằm ở đâu |
| `Suppliers` | Nhà cung cấp |
| `Customers` | Khách hàng |
| `InboundOrders` / `InboundOrderItems` | Phiếu nhập kho & chi tiết hàng nhập |
| `OutboundOrders` / `OutboundOrderItems` | Phiếu xuất kho & chi tiết hàng xuất |
| `InternalTransfers` | Phiếu điều chuyển giữa kho/khu |
| `ExpiredItemHistories` | Ghi nhận sản phẩm hết hạn đã xử lý |

---

## 🔧 Hướng dẫn cài đặt

```bash
# 1. Clone project
git clone https://github.com/PhamAnhDungdev/WarehouseManagement.git
cd WarehouseManagement/wm-be

# 2. Cấu hình chuỗi kết nối CSDL (appsettings.json)
# Ví dụ:
# "ConnectionStrings": {
#   "MyCnn": "Server=localhost;Database=WarehouseDb;Trusted_Connection=True;"
# }

# 3. Tạo database bằng Entity Framework
dotnet ef database update

# 4. Chạy API
dotnet run
