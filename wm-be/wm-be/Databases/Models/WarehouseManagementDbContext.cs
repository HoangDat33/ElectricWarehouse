using Microsoft.EntityFrameworkCore;
namespace wm_be.Databases.Models
{
    public class WarehouseManagementDbContext : DbContext
    {
        public WarehouseManagementDbContext(DbContextOptions<WarehouseManagementDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Zone> Zones { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<ZoneItem> ZoneItems { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<InboundOrder> InboundOrders { get; set; }
        public DbSet<InboundOrderItem> InboundOrderItems { get; set; }
        public DbSet<OutboundOrder> OutboundOrders { get; set; }
        public DbSet<OutboundOrderItem> OutboundOrderItems { get; set; }
        public DbSet<InternalTransfer> InternalTransfers { get; set; }
        public DbSet<ExpiredItemHistory> ExpiredItemHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Warehouse>()
                .HasOne(w => w.Manager)
                .WithMany()
                .HasForeignKey(w => w.ManageById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.AssignedWarehouse)
                .WithMany(w => w.Staffs)
                .HasForeignKey(u => u.AssignedWarehouseId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Zone>()
                .HasOne(z => z.Warehouse)
                .WithMany()
                .HasForeignKey(z => z.WarehouseId);

            modelBuilder.Entity<Product>()
                .HasOne<Category>()
                .WithMany()
                .HasForeignKey(p => p.CategoryId);

            modelBuilder.Entity<Item>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(i => i.ProductId);

            modelBuilder.Entity<ZoneItem>()
                .HasOne<Zone>()
                .WithMany()
                .HasForeignKey(zi => zi.ZoneId);

            modelBuilder.Entity<ZoneItem>()
                .HasOne<Item>()
                .WithMany()
                .HasForeignKey(zi => zi.ItemId);

            modelBuilder.Entity<InboundOrderItem>()
                .HasOne<InboundOrder>()
                .WithMany(io => io.Items)
                .HasForeignKey(ioi => ioi.InboundOrderId);

            modelBuilder.Entity<OutboundOrderItem>()
                .HasOne<OutboundOrder>()
                .WithMany(oo => oo.Items)
                .HasForeignKey(ooi => ooi.OutboundOrderId);

            //  Seeder
            modelBuilder.Seed();
        }
    }
}
