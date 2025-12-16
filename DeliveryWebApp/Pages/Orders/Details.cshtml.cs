using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DeliveryWebApp.Pages.Orders
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetailsModel(AppDbContext context)
        {
            _context = context;
        }

        public OrderDetailsViewModel OrderInfo { get; set; } = null!;
        public List<ItemDto> OrderItems { get; set; } = new();

        public class ItemDto
        {
            public string ProductName { get; set; } = "";
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal TotalPrice => Quantity * UnitPrice;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            OrderInfo = await _context.OrderDetailsReport
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (OrderInfo == null) return NotFound();

            OrderItems = await _context.OrderItems
                .Include(i => i.Product)
                .Where(i => i.OrderId == id)
                .Select(i => new ItemDto
                {
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.Product.Price
                })
                .ToListAsync();

            return Page();
        }
    }
}
