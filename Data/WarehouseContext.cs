using Microsoft.EntityFrameworkCore;
using WarehouseAPI.Models;
using WarehouseAPI.ViewModels;

namespace WarehouseAPI.Data
{
    public class WarehouseContext : DbContext
    {
        public WarehouseContext(DbContextOptions<WarehouseContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<InkCartridge> InkCartridges { get; set; }
        public DbSet<InkRequest> InkRequests { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<InventoryRequest> InventoryRequests { get; set; }
        public DbSet<InventoryRequestItem> InventoryRequestItems { get; set; }
        public DbSet<InventoryReturn> InventoryReturns { get; set; }
        public DbSet<Laptop> Laptops { get; set; }
        public DbSet<LaptopAssignment> LaptopAssignments { get; set; }
        public DbSet<LaptopReturn> LaptopReturns { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<InventoryRequestItem>()
                .HasOne(i => i.InventoryItem)
                .WithMany()
                .HasForeignKey(i => i.InventoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<InventoryReturn>()
                .HasOne(r => r.InventoryItem)
                .WithMany()
                .HasForeignKey(r => r.InventoryItemId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<InventoryRequestReportViewModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<InventoryReturnReportViewModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<InkRequestReportViewModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<LaptopReportViewModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<LaptopAssignmentReportViewModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<LaptopReturnReportViewModel>().HasNoKey().ToView(null);
        }
    }
}