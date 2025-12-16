using DeliveryWebApp.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DeliveryWebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Courier> Couriers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<OrderDetailsViewModel> OrderDetailsReport { get; set; }
        public DbSet<ProductSalesViewModel> ProductSalesStats { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresEnum<OrderStatus>();

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>()
                .Property(o => o.Status)
                .HasColumnType("order_status");

            modelBuilder.Entity<OrderDetailsViewModel>(eb =>
            {
                eb.HasNoKey();
                eb.ToView("view_order_details");
                eb.Property(v => v.OrderId).HasColumnName("order_id");
                eb.Property(v => v.CustomerName).HasColumnName("customer_name");
                eb.Property(v => v.CustomerPhone).HasColumnName("phone");
                eb.Property(v => v.OrderDate).HasColumnName("order_date");
                eb.Property(v => v.OrderStatus).HasColumnName("order_status");
                eb.Property(v => v.TotalAmount).HasColumnName("total_amount");
                eb.Property(v => v.PaymentStatus).HasColumnName("payment_status");
            });

            modelBuilder.Entity<ProductSalesViewModel>(eb =>
            {
                eb.HasNoKey();
                eb.ToView("view_product_sales");
                eb.Property(v => v.ProductName).HasColumnName("product_name");
                eb.Property(v => v.TimesOrdered).HasColumnName("times_ordered");
                eb.Property(v => v.TotalQuantitySold).HasColumnName("total_quantity_sold");
                eb.Property(v => v.TotalRevenue).HasColumnName("total_revenue");
            });
        }
    }
}