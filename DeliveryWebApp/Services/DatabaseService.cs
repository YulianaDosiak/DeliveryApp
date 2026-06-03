using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliveryWebApp.Services
{
    public class DatabaseService
    {
        private readonly AppDbContext _context;

        public DatabaseService(AppDbContext context)
        {   
            _context = context;
        }

        public async Task ChangeOrderStatusAsync(int orderId, OrderStatus newStatus)
        {
            string sql = "CALL change_order_status({0}, {1}::order_status)";
            await _context.Database.ExecuteSqlRawAsync(sql, orderId, newStatus.ToString());
        }

        public async Task<List<ProductSalesViewModel>> GetProductSalesStatsAsync()
        {
            return await _context.ProductSalesStats.ToListAsync();
        }

        public async Task<List<OrderDetailsViewModel>> GetOrderDetailsReportAsync()
        {
            return await _context.OrderDetailsReport.ToListAsync();
        }

        public async Task<List<Order>> GetOrdersByPhoneNativeAsync(string phone)
        {
            return await _context.Orders
                .FromSqlRaw(@"
                    SELECT o.* FROM orders o 
                    JOIN customers c ON o.customer_id = c.id 
                    WHERE c.phone = {0}", phone)
                .Include(o => o.Customer)
                .ToListAsync();
        }

        public async Task<bool> CreateOrderWithTransactionAsync(Order order, List<OrderItem> items)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Orders.Add(order);
                await _context.SaveChangesAsync(); //order.Id

                foreach (var item in items)
                {
                    item.OrderId = order.Id;

                    if (item.Quantity < 0)
                        throw new Exception("Negative quantity of product! Transaction is being canceled.");

                    _context.OrderItems.Add(item);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Transaction failed: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products.OrderBy(p => p.Id).ToListAsync();
        }

        public async Task CreateProductAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers.OrderBy(c => c.Name).ToListAsync();
        }

        public async Task CreateCustomerAsync(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Courier)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }
    }
}