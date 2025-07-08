using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using wm_be.Configurations;

namespace wm_be.Databases.Models
{
    public class WarehouseManagementDbContext : DbContext
    {
        public WarehouseManagementDbContext(DbContextOptions<WarehouseManagementDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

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
        public DbSet<UserZoneAssignment> UserZoneAssignments { get; set; }
        public DbSet<ProductLocation> ProductLocations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure decimal precision for OrderItem prices
            modelBuilder.Entity<InboundOrderItem>()
                .Property(ioi => ioi.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OutboundOrderItem>()
                .Property(ooi => ooi.UnitPrice)
                .HasPrecision(18, 2);

            // Product → Category (cascade delete)
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<InboundOrderItem>()
                .Property(ioi => ioi.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OutboundOrderItem>()
                .Property(ooi => ooi.UnitPrice)
                .HasPrecision(18, 2);

            // InboundOrder → InboundOrderItems (cascade delete)
            modelBuilder.Entity<InboundOrderItem>()
                .HasOne(ioi => ioi.InboundOrder)
                .WithMany(io => io.InboundOrderItems)
                .HasForeignKey(ioi => ioi.InboundOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // OutboundOrder → OutboundOrderItems (cascade delete)
            modelBuilder.Entity<OutboundOrderItem>()
                .HasOne(ooi => ooi.OutboundOrder)
                .WithMany(oo => oo.OutboundOrderItems)
                .HasForeignKey(ooi => ooi.OutboundOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // InternalTransfer → InternalTransferItems (cascade delete)
            modelBuilder.Entity<InternalTransferItem>()
                .HasOne(iti => iti.InternalTransfer)
                .WithMany(it => it.InternalTransferItems)
                .HasForeignKey(iti => iti.InternalTransferId)
                .OnDelete(DeleteBehavior.Cascade);

            // UserZoneAssignment relationships (cascade delete)
            modelBuilder.Entity<UserZoneAssignment>()
                .HasOne(uz => uz.User)
                .WithMany()
                .HasForeignKey(uz => uz.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserZoneAssignment>()
                .HasOne(uz => uz.Zone)
                .WithMany()
                .HasForeignKey(uz => uz.ZoneId)
                .OnDelete(DeleteBehavior.Cascade);

            // ProductLocation relationships (restrict delete)
            modelBuilder.Entity<ProductLocation>()
                .HasOne(pl => pl.Product)
                .WithMany()
                .HasForeignKey(pl => pl.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductLocation>()
                .HasOne(pl => pl.Zone)
                .WithMany()
                .HasForeignKey(pl => pl.ZoneId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed initial data
            modelBuilder.Seed();
        }
    }
}
