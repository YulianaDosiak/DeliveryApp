using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;

namespace DeliveryWebApp.Pages.Reports
{
    public class StatisticsModel : PageModel
    {
        private readonly AppDbContext _context;

        public StatisticsModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<ProductSalesViewModel> TopProducts { get; set; } = new List<ProductSalesViewModel>();
        public IList<OrderDetailsViewModel> RecentOrders { get; set; } = new List<OrderDetailsViewModel>();

        public async Task OnGetAsync()
        {
            TopProducts = await _context.ProductSalesStats
                .OrderByDescending(p => p.TotalRevenue)
                .ToListAsync();

            RecentOrders = await _context.OrderDetailsReport
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .ToListAsync();
        }
    }
}