using DeliveryWebApp.Models;
using Microsoft.EntityFrameworkCore; // Цей рядок обов'язковий!
using System.Collections.Generic;

namespace DeliveryWebApp.Data
{
    public class AppDbContext : DbContext
    {
        // Конструктор, який викликав помилку, тепер запрацює
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Зв'язок з таблицею складів
        public DbSet<Warehouse> Warehouses { get; set; }
    }
}