using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases
{
    public static class DbSeeder
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var baseDate = new DateTime(2024, 1, 1);

            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), Name = "Admin", Description = "Quản trị hệ thống kho điện tử", CreatedAt = baseDate, UpdatedAt = baseDate },
                new Role { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Manager", Description = "Quản lý kho hàng điện tử", CreatedAt = baseDate, UpdatedAt = baseDate },
                new Role { Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Staff", Description = "Nhân viên kho điện tử", CreatedAt = baseDate, UpdatedAt = baseDate }
            );


            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = Guid.Parse("00000001-0001-0000-0000-000000000001"),
                    Username = "admin",
                    Email = "admin@mail.com",
                    Password = "$2a$11$zz64FtulBbQQZLEPGD6JSuOwUL/0QUezTkSzSyDCQvwVem8FQkjou",
                    FullName = "Lê Minh Tuấn",
                    RoleID = Guid.Parse("99999999-9999-9999-9999-999999999999"),
                    Status = UserStatus.Active,
                    CreatedAt = baseDate,
                    UpdatedAt = baseDate
                },
                new User
                {
                    Id = Guid.Parse("00000001-0001-0000-0000-000000000002"),
                    Username = "manager",
                    Email = "manager@mail.com",
                    Password = "$2a$11$zz64FtulBbQQZLEPGD6JSuOwUL/0QUezTkSzSyDCQvwVem8FQkjou",
                    FullName = "Nguyễn Thị Hồng",
                    RoleID = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    Status = UserStatus.Active,
                    CreatedAt = baseDate,
                    UpdatedAt = baseDate
                },
                new User
                {
                    Id = Guid.Parse("00000001-0001-0000-0000-000000000003"),
                    Username = "staff1",
                    Email = "staff1@mail.com",
                    Password = "$2a$11$zz64FtulBbQQZLEPGD6JSuOwUL/0QUezTkSzSyDCQvwVem8FQkjou",
                    FullName = "Trần Văn An",
                    RoleID = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    Status = UserStatus.Active,
                    CreatedAt = baseDate,
                    UpdatedAt = baseDate
                },
                new User
                {
                    Id = Guid.Parse("00000001-0001-0000-0000-000000000004"),
                    Username = "staff2",
                    Email = "staff2@mail.com",
                    Password = "$2a$11$zz64FtulBbQQZLEPGD6JSuOwUL/0QUezTkSzSyDCQvwVem8FQkjou",
                    FullName = "Phạm Thị Lan",
                    RoleID = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    Status = UserStatus.Active,
                    CreatedAt = baseDate,
                    UpdatedAt = baseDate
                },
                new User
                {
                    Id = Guid.Parse("00000001-0001-0000-0000-000000000005"),
                    Username = "staff3",
                    Email = "staff3@mail.com",
                    Password = "$2a$11$zz64FtulBbQQZLEPGD6JSuOwUL/0QUezTkSzSyDCQvwVem8FQkjou",
                    FullName = "Đỗ Minh Khoa",
                    RoleID = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    Status = UserStatus.Active,
                    CreatedAt = baseDate,
                    UpdatedAt = baseDate
                }
            );


            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Điện thoại di động", ParentId = null, Description = "Danh mục thiết bị điện thoại", CreatedAt = baseDate, UpdatedAt = baseDate },
                new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111112"), Name = "Máy tính & Phụ kiện", ParentId = null, Description = "Danh mục máy tính và linh kiện", CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Suppliers
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444450"),
                    Name = "Công ty TNHH Samsung Việt Nam",
                    Email = "samsungvn@mail.com",
                    Phone = "0902000001",
                    Address = "KCN Yên Phong, Bắc Ninh",
                    ContactPerson = "Trần Văn Hùng",
                    TaxCode = "123456789",
                    PersonCode = "ID123456",
                    Type = SupplierType.Manufacturer,
                    Status = RecordStatus.Active,
                    Note = "Nhà cung cấp chiến lược",
                    CreatedAt = baseDate,
                    UpdatedAt = baseDate,
                    DeletedAt = null
                }
            );


            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), SerialNumber = "SN1001-XYA", SKU = "EL001", Name = "iPhone 14 Pro", Description = "Điện thoại Apple iPhone 14 Pro 128GB", Price = 20000, CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111111"), Unit = "Cái", Barcode = "123456789", Status = 1, BatchTracking = true, WarrantyPeriod = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Product { Id = Guid.Parse("44444444-4444-4444-4444-444444444445"), SerialNumber = "SN2024-ABC", SKU = "EL002", Name = "Laptop Dell XPS 13", Description = "Laptop Dell XPS 13 i7 16GB", Price = 50000, CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111112"), Unit = "Cái", Barcode = "987654321", Status = 1, BatchTracking = false, WarrantyPeriod = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Product { Id = Guid.Parse("44444444-4444-4444-4444-444444444446"), SerialNumber = "SN3012-XYZ", SKU = "EL003", Name = "Samsung Galaxy S23", Description = "Điện thoại Samsung Galaxy S23 256GB", Price = 50000, CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111111"), Unit = "Cái", Barcode = "123456780", Status = 1, BatchTracking = true, WarrantyPeriod = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Product { Id = Guid.Parse("44444444-4444-4444-4444-444444444447"), SerialNumber = "SN4455-QRS", SKU = "EL004", Name = "Tai nghe Sony WH-1000XM5", Description = "Tai nghe không dây Sony WH-1000XM5", Price = 30000, CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111112"), Unit = "Cái", Barcode = "987654322", Status = 1, BatchTracking = false, WarrantyPeriod = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Product { Id = Guid.Parse("44444444-4444-4444-4444-444444444448"), SerialNumber = "SN5067-DEF", SKU = "EL005", Name = "Oppo Find X5 Pro", Description = "Điện thoại Oppo Find X5 Pro 256GB", Price = 7000, CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111111"), Unit = "Cái", Barcode = "123456781", Status = 1, BatchTracking = true, WarrantyPeriod = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Product { Id = Guid.Parse("44444444-4444-4444-4444-444444444449"), SerialNumber = "SN1231-XKA", SKU = "EL006", Name = "Bàn phím Logitech MX Keys", Description = "Bàn phím không dây Logitech MX Keys", Price = 60000, CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111112"), Unit = "Cái", Barcode = "987654323", Status = 1, BatchTracking = false, WarrantyPeriod = null, CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Zones
            modelBuilder.Entity<Zone>().HasData(
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), Name = "Kho Linh kiện", Description = "Kho lưu trữ linh kiện điện tử", Capacity = 1000, OccupiedCapacity = 1, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777778"), Name = "Kho Sản phẩm hoàn thiện", Description = "Kho lưu trữ sản phẩm điện tử hoàn thiện", OccupiedCapacity = 1, Capacity = 1200, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777779"), Name = "Kho Smartphone", Description = "Kho lưu trữ điện thoại thông minh", Capacity = 800, OccupiedCapacity = 1, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777780"), Name = "Kho Phụ kiện", Description = "Kho lưu trữ phụ kiện điện tử", Capacity = 900, OccupiedCapacity = 1, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777781"), Name = "Kho Laptop", Description = "Kho lưu trữ máy tính xách tay", Capacity = 1100, OccupiedCapacity = 1, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777782"), Name = "Kho Âm thanh", Description = "Kho lưu trữ thiết bị âm thanh", Capacity = 1300, OccupiedCapacity = 1, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777783"), Name = "Kho Dự phòng A", Description = "Kho dự phòng cho sản phẩm điện tử", Capacity = 700, OccupiedCapacity = 0, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777784"), Name = "Kho Dự phòng B", Description = "Kho dự phòng cho phụ kiện điện tử", Capacity = 950, OccupiedCapacity = 0, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777785"), Name = "Kho Hàng mới", Description = "Kho lưu trữ hàng điện tử mới nhập", Capacity = 1000, OccupiedCapacity = 0, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777786"), Name = "Kho Hàng xuất", Description = "Kho chuẩn bị hàng điện tử xuất kho", Capacity = 1200, OccupiedCapacity = 0, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Customers
            modelBuilder.Entity<Customer>().HasData(
                 new Customer
                 {
                     Id = Guid.Parse("33333333-3333-3333-3333-333333333340"),
                     Name = "Cửa hàng Thế Giới Di Động",
                     Email = "tgdd@mail.com",
                     Phone = "0901000008",
                     Address = "123 Nguyễn Huệ, TP.HCM",
                     ContactPerson = "Nguyễn Văn A",
                     TaxCode = "TGD123456",
                     PersonCode = "P001",
                     Type = CustomerType.Retail,
                     Status = RecordStatus.Active,
                     Note = "Khách hàng lớn tại miền Nam",
                     CreatedAt = baseDate,
                     UpdatedAt = baseDate,
                     DeletedAt = null
                 },
                 new Customer
                 {
                     Id = Guid.Parse("33333333-3333-3333-3333-333333333341"),
                     Name = "Công ty FPT Shop",
                     Email = "fptshop@mail.com",
                     Phone = "0901000009",
                     Address = "45 Lê Lợi, Hà Nội",
                     ContactPerson = "Trần Thị B",
                     TaxCode = "FPT987654",
                     PersonCode = "P002",
                     Type = CustomerType.Business,
                     Status = RecordStatus.Active,
                     Note = "Đối tác chiến lược miền Bắc",
                     CreatedAt = baseDate,
                     UpdatedAt = baseDate,
                     DeletedAt = null
                 },
                 new Customer
                 {
                     Id = Guid.Parse("33333333-3333-3333-3333-333333333342"),
                     Name = "Cửa hàng CellphoneS",
                     Email = "cellphones@mail.com",
                     Phone = "0901000010",
                     Address = "78 Trần Phú, Đà Nẵng",
                     ContactPerson = "Lê Văn C",
                     TaxCode = "CPS567890",
                     PersonCode = "P003",
                     Type = CustomerType.Reseller,
                     Status = RecordStatus.Active,
                     Note = "Khách hàng thường xuyên miền Trung",
                     CreatedAt = baseDate,
                     UpdatedAt = baseDate,
                     DeletedAt = null
                 }
             );


            // Seed Inbound Orders
            modelBuilder.Entity<InboundOrder>().HasData(
                new InboundOrder { Id = Guid.Parse("bbbb1111-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN001", Status = TransferStatus.Pending, TotalAmount = 1234567, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập lô điện thoại từ Samsung", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb2222-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN002", Status = TransferStatus.Pending, TotalAmount = 2469134, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập lô laptop từ Dell", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb3333-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN003", Status = TransferStatus.Pending, TotalAmount = 3703701, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập lô tai nghe từ Sony", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb4444-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN004", Status = TransferStatus.Pending, TotalAmount = 4938268, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập lô điện thoại từ Oppo", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb5555-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN005", Status = TransferStatus.Pending, TotalAmount = 6172835, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập lô bàn phím từ Logitech", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb6666-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN006", Status = TransferStatus.Pending, TotalAmount = 7407402, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập lô linh kiện từ Samsung", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb7777-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN007", Status = TransferStatus.Pending, TotalAmount = 8641969, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập lô phụ kiện từ Sony", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb8888-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN008", Status = TransferStatus.Pending, TotalAmount = 9876536, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập lô điện thoại từ Apple", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb9999-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN009", Status = TransferStatus.Pending, TotalAmount = 11111103, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập lô laptop từ Dell", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb0000-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN010", Status = TransferStatus.Pending, TotalAmount = 12345670, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập lô phụ kiện từ Logitech", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Inbound Order Items
            modelBuilder.Entity<InboundOrderItem>().HasData(
                new InboundOrderItem
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    InboundOrderId = Guid.Parse("bbbb1111-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    ProductInfoJson = JsonSerializer.Serialize(new { SKU = "EL001", Name = "iPhone 14 Pro", Description = "Điện thoại Apple iPhone 14 Pro 128GB", Unit = "Cái", Price = 15000, Barcode = "123456789" }),
                    ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777777"),
                    Quantity = 100,
                    UnitPrice = 12345.67m,
                },
                new InboundOrderItem
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222223"),
                    InboundOrderId = Guid.Parse("bbbb2222-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    ProductInfoJson = JsonSerializer.Serialize(new { SKU = "EL002", Name = "Laptop Dell XPS 13", Description = "Laptop Dell XPS 13 i7 16GB", Unit = "Cái", Price = 25000, Barcode = "987654321" }),
                    ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777778"),
                    Quantity = 200,
                    UnitPrice = 12345.67m,
                },
                new InboundOrderItem
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222224"),
                    InboundOrderId = Guid.Parse("bbbb3333-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    ProductInfoJson = JsonSerializer.Serialize(new { SKU = "EL003", Name = "Samsung Galaxy S23", Description = "Điện thoại Samsung Galaxy S23 256GB", Unit = "Cái", Price = 20000, Barcode = "123456780" }),
                    ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777779"),
                    Quantity = 150,
                    UnitPrice = 12345.67m,
                },
                new InboundOrderItem
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222225"),
                    InboundOrderId = Guid.Parse("bbbb4444-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    ProductInfoJson = JsonSerializer.Serialize(new { SKU = "EL004", Name = "Tai nghe Sony WH-1000XM5", Description = "Tai nghe không dây Sony WH-1000XM5", Unit = "Cái", Price = 10000, Barcode = "987654322" }),
                    ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777780"),
                    Quantity = 250,
                    UnitPrice = 12345.67m,
                },
                new InboundOrderItem
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222226"),
                    InboundOrderId = Guid.Parse("bbbb5555-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    ProductInfoJson = JsonSerializer.Serialize(new { SKU = "EL005", Name = "Oppo Find X5 Pro", Description = "Điện thoại Oppo Find X5 Pro 256GB", Unit = "Cái", Price = 23000, Barcode = "123456781" }),
                    ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777781"),
                    Quantity = 300,
                    UnitPrice = 12345.67m,
                },
                new InboundOrderItem
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222227"),
                    InboundOrderId = Guid.Parse("bbbb6666-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    ProductInfoJson = JsonSerializer.Serialize(new { SKU = "EL006", Name = "Bàn phím Logitech MX Keys", Description = "Bàn phím không dây Logitech MX Keys", Unit = "Cái", Price = 5000, Barcode = "987654323" }),
                    ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777782"),
                    Quantity = 120,
                    UnitPrice = 12345.67m,
                },
                new InboundOrderItem
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222228"),
                    InboundOrderId = Guid.Parse("bbbb7777-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    ProductInfoJson = JsonSerializer.Serialize(new { SKU = "EL001", Name = "iPhone 14 Pro", Description = "Điện thoại Apple iPhone 14 Pro 128GB", Unit = "Cái", Price = 15000, Barcode = "123456789" }),
                    ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777783"),
                    Quantity = 400,
                    UnitPrice = 12345.67m,
                },
                new InboundOrderItem
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222229"),
                    InboundOrderId = Guid.Parse("bbbb8888-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    ProductInfoJson = JsonSerializer.Serialize(new { SKU = "EL002", Name = "Laptop Dell XPS 13", Description = "Laptop Dell XPS 13 i7 16GB", Unit = "Cái", Price = 25000, Barcode = "987654321" }),
                    ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777784"),
                    Quantity = 500,
                    UnitPrice = 12345.67m,
                },
                new InboundOrderItem
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222230"),
                    InboundOrderId = Guid.Parse("bbbb9999-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    ProductInfoJson = JsonSerializer.Serialize(new { SKU = "EL003", Name = "Samsung Galaxy S23", Description = "Điện thoại Samsung Galaxy S23 256GB", Unit = "Cái", Price = 20000, Barcode = "123456780" }),
                    ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777785"),
                    Quantity = 550,
                    UnitPrice = 12345.67m,
                },
                new InboundOrderItem
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222231"),
                    InboundOrderId = Guid.Parse("bbbb0000-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    ProductInfoJson = JsonSerializer.Serialize(new { SKU = "EL004", Name = "Tai nghe Sony WH-1000XM5", Description = "Tai nghe không dây Sony WH-1000XM5", Unit = "Cái", Price = 10000, Barcode = "987654322" }),
                    ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777786"),
                    Quantity = 600,
                    UnitPrice = 12345.67m,
                }
            );


            // Seed Outbound Orders
            modelBuilder.Entity<OutboundOrder>().HasData(
                new OutboundOrder { Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), CustomerId = Guid.Parse("33333333-3333-3333-3333-333333333340"), Code = "OUT001", Status = TransferStatus.Pending, TotalAmount = 5000, ShippingAddress = "123 Nguyễn Huệ, TP.HCM", ShippedDate = baseDate, Note = "Giao lô iPhone cho Thế Giới Di Động", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Outbound Order Items
            modelBuilder.Entity<OutboundOrderItem>().HasData(
                new OutboundOrderItem
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    OutboundOrderId = Guid.Parse("99999999-9999-9999-9999-999999999999"),
                    ProductInfoJson = JsonSerializer.Serialize(new { SKU = "EL001", Name = "iPhone 14 Pro", Description = "Điện thoại Apple iPhone 14 Pro 128GB", Unit = "Cái", Price = 15000, Barcode = "123456789" }),
                    ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777777"),
                    Quantity = 50,
                    UnitPrice = 700,
                }
            );

            // Seed Internal Transfers
            modelBuilder.Entity<InternalTransfer>().HasData(
                new InternalTransfer { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), Code = "IT001", Status = TransferStatus.Pending, TransferDate = baseDate, Note = "Chuyển lô tai nghe từ Kho Linh kiện sang Kho Sản phẩm hoàn thiện", CreatedByID = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedBy = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Internal Transfer Items
            modelBuilder.Entity<InternalTransferItem>().HasData(
                new InternalTransferItem
                {
                    Id = Guid.Parse("77777777-7777-7777-7777-777777777777"),
                    InternalTransferId = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                    ProductID = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    FormZoneID = Guid.Parse("77777777-7777-7777-7777-777777777777"),
                    ToZoneID = Guid.Parse("77777777-7777-7777-7777-777777777778"),
                    Quantity = 50,
                    ItemNote = "Seeded item",
                    Status = TransferStatus.Pending
                }
            );


            // Seed Product Locations
            modelBuilder.Entity<ProductLocation>().HasData(
                new ProductLocation { Id = Guid.Parse("88888888-8888-8888-8888-888888888888"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444444"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777777"), CreatedAt = baseDate, UpdateAt = baseDate },
                new ProductLocation { Id = Guid.Parse("88888888-8888-8888-8888-888888888889"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444445"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777778"), CreatedAt = baseDate, UpdateAt = baseDate },
                new ProductLocation { Id = Guid.Parse("88888888-8888-8888-8888-888888888890"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444446"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777779"), CreatedAt = baseDate, UpdateAt = baseDate },
                new ProductLocation { Id = Guid.Parse("88888888-8888-8888-8888-888888888891"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444447"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777780"), CreatedAt = baseDate, UpdateAt = baseDate },
                new ProductLocation { Id = Guid.Parse("88888888-8888-8888-8888-888888888892"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444448"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777781"), CreatedAt = baseDate, UpdateAt = baseDate },
                new ProductLocation { Id = Guid.Parse("88888888-8888-8888-8888-888888888893"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444449"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777782"), CreatedAt = baseDate, UpdateAt = baseDate }
            );

            // Seed User Zone Assignments
            modelBuilder.Entity<UserZoneAssignment>().HasData(
                new UserZoneAssignment { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), UserId = Guid.Parse("00000001-0001-0000-0000-000000000001"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777777"), StartDate = baseDate, EndDate = baseDate.AddMonths(6), IsActive = true, Note = "Phân công quản lý Kho Linh kiện", AssignedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), CreatedAt = baseDate, UpdatedAt = baseDate }
            );
        }
    }
}