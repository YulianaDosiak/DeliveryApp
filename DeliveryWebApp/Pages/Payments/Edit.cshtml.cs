using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace DeliveryWebApp.Pages.Payments
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Payment Payment { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var payment = await _context.Payments.FirstOrDefaultAsync(m => m.Id == id);
            if (payment == null) return NotFound();

            Payment = payment;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            bool orderExists = await _context.Orders.AnyAsync(o => o.Id == Payment.OrderId);
            if (!orderExists)
            {
                ModelState.AddModelError("Payment.OrderId", "Order ID not found!");
                return Page();
            }

            Payment.PaymentDate = DateTime.SpecifyKind(Payment.PaymentDate, DateTimeKind.Utc);

            _context.Attach(Payment).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Payments.AnyAsync(e => e.Id == Payment.Id)) return NotFound();
                else throw;
            }

            return RedirectToPage("./Index");
        }
    }
}