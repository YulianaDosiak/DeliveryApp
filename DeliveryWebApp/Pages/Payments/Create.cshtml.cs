using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliveryWebApp.Pages.Payments
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Payment Payment { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            Payment = new Payment
            {
                PaymentDate = DateTime.Now,
                Status = "Pending",
                Method = "Cash"
            };

            var ordersWithPayments = await _context.Payments.Select(p => p.OrderId).ToListAsync();

            ViewData["OrderId"] = new SelectList(_context.Orders
                .Where(o => !ordersWithPayments.Contains(o.Id))
                .OrderByDescending(o => o.Id)
                .Select(o => new { o.Id, Description = $"Order #{o.Id} - {o.Customer.Name}" }),
                "Id", "Description");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            bool paymentExists = await _context.Payments.AnyAsync(p => p.OrderId == Payment.OrderId);
            if (paymentExists)
            {
                ModelState.AddModelError("", "Payment for this order already exists.");

                var ordersWithPayments = await _context.Payments.Select(p => p.OrderId).ToListAsync();
                ViewData["OrderId"] = new SelectList(_context.Orders
                    .Where(o => !ordersWithPayments.Contains(o.Id))
                    .OrderByDescending(o => o.Id)
                    .Select(o => new { o.Id, Description = $"Order #{o.Id} - {o.Customer.Name}" }),
                    "Id", "Description");

                return Page();
            }

            ModelState.Remove("Payment.Order");

            if (!ModelState.IsValid)
            {
                var ordersWithPayments = await _context.Payments.Select(p => p.OrderId).ToListAsync();
                ViewData["OrderId"] = new SelectList(_context.Orders
                    .Where(o => !ordersWithPayments.Contains(o.Id))
                    .OrderByDescending(o => o.Id)
                    .Select(o => new { o.Id, Description = $"Order #{o.Id} - {o.Customer.Name}" }),
                    "Id", "Description");
                return Page();
            }

            _context.Payments.Add(Payment);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}