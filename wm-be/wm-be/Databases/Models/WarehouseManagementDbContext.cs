using Microsoft.EntityFrameworkCore;

namespace wm_be.Databases.Models
{
    public class WarehouseManagementDbContext : DbContext
    {
        public WarehouseManagementDbContext(DbContextOptions<WarehouseManagementDbContext> options)
            : base(options) { }

        // Define DbSets for each entity
        public DbSet<User> Users { get; set; }
        public DbSet<Zone> Zones { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<InboundOrder> InboundOrders { get; set; }
        public DbSet<InboundOrderItem> InboundOrderItems { get; set; }
        public DbSet<OutboundOrder> OutboundOrders { get; set; }
        public DbSet<OutboundOrderItem> OutboundOrderItems { get; set; }
        public DbSet<InternalTransfer> InternalTransfers { get; set; }
        public DbSet<InternalTransferItem> InternalTransferItems { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<UserZoneAssignment> UserZoneAssignments { get; set; }
        public DbSet<ProductLocation> ProductLocations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure decimal precision for UnitPrice properties
            modelBuilder
                .Entity<InboundOrderItem>()
                .Property(ioi => ioi.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder
                .Entity<OutboundOrderItem>()
                .Property(ooi => ooi.UnitPrice)
                .HasPrecision(18, 2);

            // Configure relationships and keys here if necessary

            modelBuilder
                .Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade); // Ensure that deletion of Category removes associated Products

            modelBuilder
                .Entity<InboundOrderItem>()
                .HasOne(ioi => ioi.InboundOrder)
                .WithMany(io => io.InboundOrderItems)
                .HasForeignKey(ioi => ioi.InboundOrderId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete for inbound order items

            modelBuilder
                .Entity<OutboundOrderItem>()
                .HasOne(oo => oo.OutboundOrder)
                .WithMany(oo => oo.OutboundOrderItems)
                .HasForeignKey(oo => oo.OutboundOrderId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete for outbound order items

            modelBuilder
                .Entity<InternalTransferItem>()
                .HasOne(iti => iti.InternalTransfer)
                .WithMany(it => it.InternalTransferItems)
                .HasForeignKey(iti => iti.InternalTransferId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete for internal transfer items

            modelBuilder
                .Entity<UserZoneAssignment>()
                .HasOne(uz => uz.User)
                .WithMany()
                .HasForeignKey(uz => uz.UserId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete for user-zone assignments

            modelBuilder
                .Entity<UserZoneAssignment>()
                .HasOne(uz => uz.Zone)
                .WithMany()
                .HasForeignKey(uz => uz.ZoneId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete for zone assignments

            modelBuilder
                .Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany()
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete for user-role assignments

            modelBuilder
                .Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany()
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete for user-role assignments

            modelBuilder
                .Entity<ProductLocation>()
                .HasOne(pl => pl.Product)
                .WithMany()
                .HasForeignKey(pl => pl.ProductId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deletion of products that have locations

            modelBuilder
                .Entity<ProductLocation>()
                .HasOne(pl => pl.Zone)
                .WithMany()
                .HasForeignKey(pl => pl.ZoneId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deletion of zones that have products in them

            // Seed data if necessary
            modelBuilder.Seed();
        }
    }
}
