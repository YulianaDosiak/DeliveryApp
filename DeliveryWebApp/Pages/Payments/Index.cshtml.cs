using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace DeliveryWebApp.Pages.Payments
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Payment> Payments { get; set; } = new List<Payment>();

        public async Task OnGetAsync()
        {
            Payments = await _context.Payments
                .Include(p => p.Order)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostPayAsync(int orderId)
        {
            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.OrderId == orderId);

            if (payment != null)
            {
                payment.Status = "Paid";
                payment.Method = "Card";
                payment.PaymentDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}