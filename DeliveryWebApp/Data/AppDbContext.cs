using Microsoft.EntityFrameworkCore;
using DeliveryWebApp.Models;

namespace DeliveryWebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<Courier> Couriers { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Courier>().ToTable("couriers");
            modelBuilder.Entity<Order>().ToTable("orders");
            modelBuilder.Entity<Warehouse>().ToTable("warehouses");
            modelBuilder.Entity<Delivery>().ToTable("deliveries");
            modelBuilder.Entity<Payment>().ToTable("payments");
            modelBuilder.Entity<Customer>().ToTable("customers");
            modelBuilder.Entity<Product>().ToTable("products");

        }
    }
}