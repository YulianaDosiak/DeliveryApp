using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;
using DeliveryWebApp.Data;
using Microsoft.EntityFrameworkCore;

namespace DeliveryWebApp.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly DatabaseService _dbService;
        private readonly AppDbContext _context;

        public CreateModel(DatabaseService dbService, AppDbContext context)
        {
            _dbService = dbService;
            _context = context;
        }

        [BindProperty] public int CustomerId { get; set; }
        [BindProperty] public int? CourierId { get; set; }
        [BindProperty] public int ProductId { get; set; }
        [BindProperty] public int Quantity { get; set; } = 1;

        public List<SelectListItem> CustomerList { get; set; } = new();
        public List<SelectListItem> ProductList { get; set; } = new();
        public List<SelectListItem> CourierList { get; set; } = new();

        public async Task OnGetAsync()
        {
            CustomerList = await _context.Customers
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();

            ProductList = await _context.Products
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name })
                .ToListAsync();

            CourierList = await _context.Couriers
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || CustomerId == 0 || ProductId == 0)
            {
                await OnGetAsync();
                return Page();
            }

            var order = new Order
            {
                CustomerId = CustomerId,
                CourierId = CourierId,
                Status = OrderStatus.Pending
            };

            var items = new List<OrderItem>
            {
                new OrderItem { ProductId = ProductId, Quantity = Quantity }
            };

            bool success = await _dbService.CreateOrderWithTransactionAsync(order, items);
            if (!success)
            {
                ModelState.AddModelError("", "Failed to create order");
                await OnGetAsync();
                return Page();
            }

            return RedirectToPage("Index");
        }
    }
}
