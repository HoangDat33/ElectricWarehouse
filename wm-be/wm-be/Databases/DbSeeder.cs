using System;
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
                new Role { Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), Name = "Admin", Description = "Quản trị hệ thống", CreatedAt = baseDate, UpdatedAt = baseDate },
                new Role { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Manager", Description = "Quản lý kho", CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User { Id = Guid.Parse("00000001-0001-0000-0000-000000000001"), Username = "admin", Email = "admin@mail.com", Password = "hashedPassword1", FullName = "Nguyễn Văn A", RoleID = Guid.Parse("99999999-9999-9999-9999-999999999999"), Status = UserStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new User { Id = Guid.Parse("00000001-0001-0000-0000-000000000002"), Username = "manager", Email = "manager@mail.com", Password = "hashedPassword2", FullName = "Trần Thị B", RoleID = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Status = UserStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Dược phẩm", ParentId = null, Description = "Danh mục dược phẩm", CreatedAt = baseDate, UpdatedAt = baseDate },
                new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111112"), Name = "Thực phẩm", ParentId = null, Description = "Danh mục thực phẩm", CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Suppliers
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { Id = Guid.Parse("44444444-4444-4444-4444-444444444450"), Name = "Nhà cung cấp A", Email = "supplierA@mail.com", Phone = "0902000001", Address = "Hà Nội", ContactPerson = "Nguyễn Văn A", TaxCode = "123456789", IsApproved = true, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), SKU = "P001", Name = "Sản phẩm A", Description = "Mô tả sản phẩm A", CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111111"), Unit = "Cái", Barcode = "123456789", BatchTracking = true, ExpiryDate = baseDate.AddYears(1), CreatedAt = baseDate, UpdatedAt = baseDate },
                new Product { Id = Guid.Parse("44444444-4444-4444-4444-444444444445"), SKU = "P002", Name = "Sản phẩm B", Description = "Mô tả sản phẩm B", CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111112"), Unit = "Hộp", Barcode = "987654321", BatchTracking = false, ExpiryDate = baseDate.AddYears(2), CreatedAt = baseDate, UpdatedAt = baseDate },
                new Product { Id = Guid.Parse("44444444-4444-4444-4444-444444444446"), SKU = "P003", Name = "Sản phẩm C", Description = "Mô tả sản phẩm C", CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111111"), Unit = "Cái", Barcode = "123456780", BatchTracking = true, ExpiryDate = baseDate.AddYears(1), CreatedAt = baseDate, UpdatedAt = baseDate },
                new Product { Id = Guid.Parse("44444444-4444-4444-4444-444444444447"), SKU = "P004", Name = "Sản phẩm D", Description = "Mô tả sản phẩm D", CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111112"), Unit = "Hộp", Barcode = "987654322", BatchTracking = false, ExpiryDate = baseDate.AddYears(2), CreatedAt = baseDate, UpdatedAt = baseDate },
                new Product { Id = Guid.Parse("44444444-4444-4444-4444-444444444448"), SKU = "P005", Name = "Sản phẩm E", Description = "Mô tả sản phẩm E", CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111111"), Unit = "Cái", Barcode = "123456781", BatchTracking = true, ExpiryDate = baseDate.AddYears(1), CreatedAt = baseDate, UpdatedAt = baseDate },
                new Product { Id = Guid.Parse("44444444-4444-4444-4444-444444444449"), SKU = "P006", Name = "Sản phẩm F", Description = "Mô tả sản phẩm F", CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111112"), Unit = "Hộp", Barcode = "987654323", BatchTracking = false, ExpiryDate = baseDate.AddYears(2), CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Zones
            modelBuilder.Entity<Zone>().HasData(
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), Name = "Kho A", Description = "Kho chứa dược phẩm", Capacity = 1000, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777778"), Name = "Kho B", Description = "Kho chứa thực phẩm", Capacity = 1200, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777779"), Name = "Kho C", Description = "Kho chứa dược phẩm", Capacity = 800, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777780"), Name = "Kho D", Description = "Kho chứa thực phẩm", Capacity = 900, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777781"), Name = "Kho E", Description = "Kho chứa dược phẩm", Capacity = 1100, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777782"), Name = "Kho F", Description = "Kho chứa thực phẩm", Capacity = 1300, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777783"), Name = "Kho G", Description = "Kho chứa dược phẩm", Capacity = 700, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777784"), Name = "Kho H", Description = "Kho chứa thực phẩm", Capacity = 950, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777785"), Name = "Kho I", Description = "Kho chứa dược phẩm", Capacity = 1000, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate },
                new Zone { Id = Guid.Parse("77777777-7777-7777-7777-777777777786"), Name = "Kho J", Description = "Kho chứa thực phẩm", Capacity = 1200, Status = RecordStatus.Active, CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Customers
            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = Guid.Parse("33333333-3333-3333-3333-333333333340"), Name = "Phan Thị H", Email = "h@mail.com", Phone = "0901000008", Address = "Hải Phòng", CreatedAt = baseDate, UpdatedAt = baseDate, DeletedAt = null },
                new Customer { Id = Guid.Parse("33333333-3333-3333-3333-333333333341"), Name = "Nguyễn Văn I", Email = "i@mail.com", Phone = "0901000009", Address = "Hà Tĩnh", CreatedAt = baseDate, UpdatedAt = baseDate, DeletedAt = null },
                new Customer { Id = Guid.Parse("33333333-3333-3333-3333-333333333342"), Name = "Trần Thị J", Email = "j@mail.com", Phone = "0901000010", Address = "Bến Tre", CreatedAt = baseDate, UpdatedAt = baseDate, DeletedAt = null }
            );

            // Seed Inbound Orders
            modelBuilder.Entity<InboundOrder>().HasData(
                new InboundOrder { Id = Guid.Parse("bbbb1111-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN001", Status = TransferStatus.Pending, TotalAmount = 1234567, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập hàng từ nhà cung cấp A", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb2222-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN002", Status = TransferStatus.Pending, TotalAmount = 2469134, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập hàng từ nhà cung cấp A", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb3333-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN003", Status = TransferStatus.Pending, TotalAmount = 3703701, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập hàng từ nhà cung cấp A", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb4444-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN004", Status = TransferStatus.Pending, TotalAmount = 4938268, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập hàng từ nhà cung cấp A", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb5555-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN005", Status = TransferStatus.Pending, TotalAmount = 6172835, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập hàng từ nhà cung cấp A", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb6666-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN006", Status = TransferStatus.Pending, TotalAmount = 7407402, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập hàng từ nhà cung cấp A", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb7777-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN007", Status = TransferStatus.Pending, TotalAmount = 8641969, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập hàng từ nhà cung cấp A", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb8888-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN008", Status = TransferStatus.Pending, TotalAmount = 9876536, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập hàng từ nhà cung cấp A", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb9999-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN009", Status = TransferStatus.Pending, TotalAmount = 11111103, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập hàng từ nhà cung cấp A", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate },
                new InboundOrder { Id = Guid.Parse("bbbb0000-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), SupplierId = Guid.Parse("44444444-4444-4444-4444-444444444450"), Code = "IN010", Status = TransferStatus.Pending, TotalAmount = 12345670, ExpectedDate = baseDate, ReceivedDate = baseDate, Note = "Nhập hàng từ nhà cung cấp A", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Inbound Order Items
            modelBuilder.Entity<InboundOrderItem>().HasData(
                new InboundOrderItem { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), InboundOrderId = Guid.Parse("bbbb1111-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444444"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777777"), Quantity = 100, UnitPrice = 12345.67m, BatchNumber = "Batch001", ExpiryDate = baseDate.AddMonths(6) },
                new InboundOrderItem { Id = Guid.Parse("22222222-2222-2222-2222-222222222223"), InboundOrderId = Guid.Parse("bbbb2222-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444445"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777778"), Quantity = 200, UnitPrice = 12345.67m, BatchNumber = "Batch002", ExpiryDate = baseDate.AddMonths(6) },
                new InboundOrderItem { Id = Guid.Parse("22222222-2222-2222-2222-222222222224"), InboundOrderId = Guid.Parse("bbbb3333-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444446"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777779"), Quantity = 150, UnitPrice = 12345.67m, BatchNumber = "Batch003", ExpiryDate = baseDate.AddMonths(6) },
                new InboundOrderItem { Id = Guid.Parse("22222222-2222-2222-2222-222222222225"), InboundOrderId = Guid.Parse("bbbb4444-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444447"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777780"), Quantity = 250, UnitPrice = 12345.67m, BatchNumber = "Batch004", ExpiryDate = baseDate.AddMonths(6) },
                new InboundOrderItem { Id = Guid.Parse("22222222-2222-2222-2222-222222222226"), InboundOrderId = Guid.Parse("bbbb5555-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444448"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777781"), Quantity = 300, UnitPrice = 12345.67m, BatchNumber = "Batch005", ExpiryDate = baseDate.AddMonths(6) },
                new InboundOrderItem { Id = Guid.Parse("22222222-2222-2222-2222-222222222227"), InboundOrderId = Guid.Parse("bbbb6666-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444449"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777782"), Quantity = 120, UnitPrice = 12345.67m, BatchNumber = "Batch006", ExpiryDate = baseDate.AddMonths(6) },
                new InboundOrderItem { Id = Guid.Parse("22222222-2222-2222-2222-222222222228"), InboundOrderId = Guid.Parse("bbbb7777-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444444"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777783"), Quantity = 400, UnitPrice = 12345.67m, BatchNumber = "Batch007", ExpiryDate = baseDate.AddMonths(6) },
                new InboundOrderItem { Id = Guid.Parse("22222222-2222-2222-2222-222222222229"), InboundOrderId = Guid.Parse("bbbb8888-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444445"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777784"), Quantity = 500, UnitPrice = 12345.67m, BatchNumber = "Batch008", ExpiryDate = baseDate.AddMonths(6) },
                new InboundOrderItem { Id = Guid.Parse("22222222-2222-2222-2222-222222222230"), InboundOrderId = Guid.Parse("bbbb9999-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444446"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777785"), Quantity = 550, UnitPrice = 12345.67m, BatchNumber = "Batch009", ExpiryDate = baseDate.AddMonths(6) },
                new InboundOrderItem { Id = Guid.Parse("22222222-2222-2222-2222-222222222231"), InboundOrderId = Guid.Parse("bbbb0000-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444447"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777786"), Quantity = 600, UnitPrice = 12345.67m, BatchNumber = "Batch010", ExpiryDate = baseDate.AddMonths(6) }
            );

            // Seed Outbound Orders
            modelBuilder.Entity<OutboundOrder>().HasData(
                new OutboundOrder { Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), CustomerId = Guid.Parse("33333333-3333-3333-3333-333333333340"), Code = "OUT001", Status = TransferStatus.Pending, TotalAmount = 5000, ShippingAddress = "Hải Phòng", ShippedDate = baseDate, Note = "Giao hàng cho khách H", CreatedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedById = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Outbound Order Items
            modelBuilder.Entity<OutboundOrderItem>().HasData(
                new OutboundOrderItem { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), OutboundOrderId = Guid.Parse("99999999-9999-9999-9999-999999999999"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444444"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777777"), Quantity = 50, UnitPrice = 700, BatchNumber = "Batch001" }
            );

            // Seed Internal Transfers
            modelBuilder.Entity<InternalTransfer>().HasData(
                new InternalTransfer { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), Code = "IT001", Status = TransferStatus.Pending, TransferDate = baseDate, Note = "Chuyển hàng từ kho A đến kho B", CreatedByID = Guid.Parse("00000001-0001-0000-0000-000000000001"), ApprovedBy = null, ApprovedAt = null, CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed Internal Transfer Items
            modelBuilder.Entity<InternalTransferItem>().HasData(
                new InternalTransferItem { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), InternalTransferId = Guid.Parse("66666666-6666-6666-6666-666666666666"), ProductID = Guid.Parse("44444444-4444-4444-4444-444444444444"), FormZoneID = Guid.Parse("77777777-7777-7777-7777-777777777777"), ToZoneID = Guid.Parse("77777777-7777-7777-7777-777777777778"), Quantity = 50, Batch = "Batch001" }
            );

            // Seed Product Locations
            modelBuilder.Entity<ProductLocation>().HasData(
                new ProductLocation { Id = Guid.Parse("88888888-8888-8888-8888-888888888888"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444444"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777777"), Quantity = 100, UpdateAt = baseDate },
                new ProductLocation { Id = Guid.Parse("88888888-8888-8888-8888-888888888889"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444445"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777778"), Quantity = 200, UpdateAt = baseDate },
                new ProductLocation { Id = Guid.Parse("88888888-8888-8888-8888-888888888890"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444446"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777779"), Quantity = 150, UpdateAt = baseDate },
                new ProductLocation { Id = Guid.Parse("88888888-8888-8888-8888-888888888891"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444447"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777780"), Quantity = 250, UpdateAt = baseDate },
                new ProductLocation { Id = Guid.Parse("88888888-8888-8888-8888-888888888892"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444448"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777781"), Quantity = 300, UpdateAt = baseDate },
                new ProductLocation { Id = Guid.Parse("88888888-8888-8888-8888-888888888893"), ProductId = Guid.Parse("44444444-4444-4444-4444-444444444449"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777782"), Quantity = 120, UpdateAt = baseDate }
            );

            // Seed User Roles
            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), UserId = Guid.Parse("00000001-0001-0000-0000-000000000001"), RoleId = Guid.Parse("99999999-9999-9999-9999-999999999999"), CreatedAt = baseDate, UpdatedAt = baseDate }
            );

            // Seed User Zone Assignments
            modelBuilder.Entity<UserZoneAssignment>().HasData(
                new UserZoneAssignment { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), UserId = Guid.Parse("00000001-0001-0000-0000-000000000001"), ZoneId = Guid.Parse("77777777-7777-7777-7777-777777777777"), StartDate = baseDate, EndDate = baseDate.AddMonths(6), IsActive = true, Note = "Phân công kho A", AssignedById = Guid.Parse("00000001-0001-0000-0000-000000000001"), CreatedAt = baseDate, UpdatedAt = baseDate }
            );
        }
    }
}