using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DeliveryWebApp.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Please select a customer")]
        public int CustomerId { get; set; }

        [BindProperty]
        public int? CourierId { get; set; }

        [BindProperty]
        [Range(1, int.MaxValue, ErrorMessage = "Product not selected")]
        public int ProductId { get; set; }

        [BindProperty]
        [Range(1, 1000, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; } = 1;

        public List<SelectListItem> CustomerList { get; set; } = new();
        public List<SelectListItem> CourierList { get; set; } = new();
        public List<SelectListItem> ProductList { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadDropdowns();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return Page();
            }

            bool hasPendingOrder = await _context.Orders.AnyAsync(o =>
                o.CustomerId == CustomerId &&
                o.Status == OrderStatus.Pending);

            if (hasPendingOrder)
            {
                ModelState.AddModelError("", "This customer already has a pending order. Please complete or cancel it first.");
                await LoadDropdowns();
                return Page();
            }

            var order = new Order
            {
                CustomerId = CustomerId,
                CourierId = CourierId,
                OrderDate = DateTime.Now,
                Status = OrderStatus.Pending
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            if (ProductId > 0)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = ProductId,
                    Quantity = Quantity
                };
                _context.OrderItems.Add(orderItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Edit", new { id = order.Id });
        }

        private async Task LoadDropdowns()
        {
            CustomerList = await _context.Customers
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();

            CourierList = await _context.Couriers
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();

            ProductList = await _context.Products
                .OrderBy(p => p.Name)
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = $"{p.Name} ({p.Price:N2} ₴)" })
                .ToListAsync();
        }
    }
}