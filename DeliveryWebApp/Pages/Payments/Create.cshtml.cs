using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace DeliveryWebApp.Pages.Payments
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            var orderList = _context.Orders.Select(o => new
            {
                Id = o.Id,
                DisplayText = $"Order #{o.Id} (Customer ID: {o.CustomerId})"
            });
            ViewData["OrderId"] = new SelectList(orderList, "Id", "DisplayText");
            return Page();
        }

        [BindProperty]
        public Payment Payment { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!_context.Orders.Any(o => o.Id == Payment.OrderId))
            {
                ModelState.AddModelError("Payment.OrderId", "Error: Order with this ID does not exist!");
            }

            if (Payment.Amount <= 0)
            {
                ModelState.AddModelError("Payment.Amount", "Amount must be greater than 0");
            }

            if (!ModelState.IsValid)
            {
                var orderList = _context.Orders.Select(o => new
                {
                    Id = o.Id,
                    DisplayText = $"Order #{o.Id} (Customer ID: {o.CustomerId})"
                });
                ViewData["OrderId"] = new SelectList(orderList, "Id", "DisplayText");
                return Page();
            }

            Payment.PaymentDate = DateTime.SpecifyKind(Payment.PaymentDate, DateTimeKind.Utc);

            _context.Payments.Add(Payment);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}