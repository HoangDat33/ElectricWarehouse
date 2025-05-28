using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Databases
{
    public static class DbSeeder
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var users = Enumerable.Range(1, 5).Select(i => new User
            { 
                Id = GenGuid("00000000", i),
                Username = $"user{i}",
                Email = $"user{i}@warehouse.com",
                Password = "hashed123",
                FirstName = "User",
                LastName = $"{i}",
                Phone = $"090000000{i}",
                Role = UserRole.Admin,
                Status = UserStatus.Active,
                Avatar = "",
                CreatedAt = new DateTime(2024, 1, i),
                UpdatedAt = new DateTime(2024, 1, i)
            }).ToList();
            modelBuilder.Entity<User>().HasData(users);

            var warehouses = Enumerable.Range(1, 3).Select(i => new Warehouse
            {
                Id = GenGuid("10000000", i + 1),
                Name = $"Kho Vùng {i}",
                Address = $"Địa chỉ kho {i}",
                TotalCapacity = 10000,
                CurrentCapacity = 5000,
                Status = RecordStatus.Active,
                ManageById = users[i % users.Count].Id,
                CreatedAt = new DateTime(2024, 1, i),
                UpdatedAt = new DateTime(2024, 1, i)
            }).ToList();
            modelBuilder.Entity<Warehouse>().HasData(warehouses);

            var zones = warehouses.SelectMany((w, wi) => Enumerable.Range(1, 2).Select(z => new Zone
            {
                Id = GenGuid("20000000", wi * 2 + z),
                WarehouseId = w.Id,
                Name = $"Zone {z} - {w.Name}",
                TempMin = -18,
                TempMax = -5,
                TotalCapacity = 4000,
                CurrentCapacity = 2000,
                Status = RecordStatus.Active
            })).ToList();
            modelBuilder.Entity<Zone>().HasData(zones);

            var categories = new[] { "Thịt", "Rau củ", "Đồ khô", "Đồ đông lạnh", "Gia vị" }.Select((name, i) => new Category
            {
                Id = GenGuid("30000000", i + 1),
                Name = name,
                Status = RecordStatus.Active,
                Reason = "Seed",
                IsApproved = true,
                CreatedById = users[0].Id,
                UpdatedById = users[0].Id
            }).ToList();
            modelBuilder.Entity<Category>().HasData(categories);

            var products = Enumerable.Range(1, 10).Select(i => new Product
            {
                Id = GenGuid("40000000", i),
                Name = $"Sản phẩm {i}",
                CategoryId = categories[i % categories.Count].Id,
                TempMin = -2,
                TempMax = 2,
                Image = "default.jpg",
                CreatedById = users[0].Id,
                UpdatedById = users[0].Id
            }).ToList();
            modelBuilder.Entity<Product>().HasData(products);

            var items = products.Select((p, i) => new Item
            {
                Id = GenGuid("50000000", i + 1),
                ProductId = p.Id,
                ExpiredDate = new DateTime(2024, 12, 31).AddDays(i),
                Status = RecordStatus.Active
            }).ToList();
            modelBuilder.Entity<Item>().HasData(items);

            var zoneItems = items.Take(5).Select((item, i) => new ZoneItem
            {
                Id = GenGuid("60000000", i),
                ZoneId = zones[i].Id,
                ItemId = item.Id,
                Quantity = 100 + i * 10
            }).ToList();
            modelBuilder.Entity<ZoneItem>().HasData(zoneItems);

            var suppliers = Enumerable.Range(1, 5).Select(i => new Supplier
            {
                Id = GenGuid("70000000", i + 1),
                Name = $"Nhà cung cấp {i}",
                Phone = $"09123456{i:D2}",
                Email = $"supplier{i}@mail.com",
                Address = $"Địa chỉ NCC {i}",
                TaxCode = $"TAX{i:D4}",
                Status = RecordStatus.Active,
                IsApproved = true
            }).ToList();
            modelBuilder.Entity<Supplier>().HasData(suppliers);

            var customers = Enumerable.Range(1, 5).Select(i => new Customer
            {
                Id = GenGuid("80000000", i),
                Name = $"Khách hàng {i}",
                Phone = $"09988888{i:D2}",
                Address = $"Địa chỉ KH {i}",
                Status = RecordStatus.Active,
                IsApproved = true
            }).ToList();
            modelBuilder.Entity<Customer>().HasData(customers);

            var inboundOrders = Enumerable.Range(1, 5).Select(i => new InboundOrder
            {
                Id = GenGuid("90000000", i + 1),
                SupplierId = suppliers[i % suppliers.Count].Id,
                ZoneId = zones[i % zones.Count].Id,
                Signed = $"Người nhận {i}",
                CreatedAt = new DateTime(2024, 2, i),
                CreatedById = users[0].Id
            }).ToList();
            modelBuilder.Entity<InboundOrder>().HasData(inboundOrders);

            var inboundItems = inboundOrders.Select((order, i) => new InboundOrderItem
            {
                Id = GenGuid("91000000", i),
                InboundOrderId = order.Id,
                ProductId = products[i % products.Count].Id,
                Quantity = 50 + i * 5,
                ExpiredDate = new DateTime(2025, 1, i + 1)
            }).ToList();
            modelBuilder.Entity<InboundOrderItem>().HasData(inboundItems);

            var outboundOrders = Enumerable.Range(1, 5).Select(i => new OutboundOrder
            {
                Id = GenGuid("92000000", i + 1),
                CustomerId = customers[i % customers.Count].Id,
                Signed = $"Người xuất {i}",
                Quantity = 30 + i * 10,
                CreatedAt = new DateTime(2024, 3, i),
                CreatedById = users[1].Id
            }).ToList();
            modelBuilder.Entity<OutboundOrder>().HasData(outboundOrders);

            var outboundItems = outboundOrders.Select((order, i) => new OutboundOrderItem
            {
                Id = GenGuid("93000000", i),
                OutboundOrderId = order.Id,
                ZoneItemId = zoneItems[i % zoneItems.Count].Id,
                Quantity = 20 + i
            }).ToList();
            modelBuilder.Entity<OutboundOrderItem>().HasData(outboundItems);

            var transfers = Enumerable.Range(1, 5).Select(i => new InternalTransfer
            {
                Id = GenGuid("94000000", i + 1),
                ZoneItemId = zoneItems[i % zoneItems.Count].Id,
                SourceWarehouseId = warehouses[0].Id,
                ReceiverWarehouseId = warehouses[1].Id,
                ReceiverZoneId = zones[1].Id,
                Quantity = 10 + i * 2,
                Reason = "Luân chuyển định kỳ",
                Status = TransferStatus.Approved,
                CreatedAt = new DateTime(2024, 4, i)
            }).ToList();
            modelBuilder.Entity<InternalTransfer>().HasData(transfers);

            var expiredItems = zoneItems.Select((zi, i) => new ExpiredItemHistory
            {
                Id = GenGuid("95000000", i),
                ZoneItemId = zi.Id,
                Note = $"Hết hạn đợt {i + 1}"
            }).ToList();
            modelBuilder.Entity<ExpiredItemHistory>().HasData(expiredItems);
        }

        private static Guid GenGuid(string prefix, int index)
        {
            return Guid.Parse($"{prefix}-0000-0000-0000-{index.ToString("D12")}");
        }
    }

}
