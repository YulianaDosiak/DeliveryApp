using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliveryWebApp.Pages.Orders
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = null!;

        public List<SelectListItem> CourierList { get; set; } = new();
        public SelectList StatusList { get; set; } = null!;
        public List<SelectListItem> ProductList { get; set; } = new();

        public bool ShowCancelWarning { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (Order == null) return NotFound();

            await LoadDropdowns();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var dbOrder = await _context.Orders.FindAsync(Order.Id);
            if (dbOrder == null) return NotFound();

            dbOrder.CourierId = Order.CourierId;
            dbOrder.Status = Order.Status;

            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
        public async Task<IActionResult> OnPostAddOrderItemAsync(int orderId, int productId, int quantity)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) return NotFound();

            if (quantity < 1) return RedirectToPage(new { id = orderId });

            var existingItem = order.OrderItems.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                order.OrderItems.Add(new OrderItem
                {
                    OrderId = orderId,
                    ProductId = productId,
                    Quantity = quantity
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToPage(new { id = orderId });
        }

        public async Task<IActionResult> OnPostDeleteOrderItemAsync(int itemId)
        {
            var item = await _context.OrderItems.FindAsync(itemId);
            if (item != null)
            {
                int orderId = item.OrderId;
                _context.OrderItems.Remove(item);
                await _context.SaveChangesAsync();
                return RedirectToPage(new { id = orderId });
            }
            return RedirectToPage("Index");
        }

        private async Task LoadDropdowns()
        {
            CourierList = await _context.Couriers
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();

            ProductList = await _context.Products
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name })
                .ToListAsync();

            StatusList = new SelectList(Enum.GetValues(typeof(OrderStatus)));
        }
    }
}