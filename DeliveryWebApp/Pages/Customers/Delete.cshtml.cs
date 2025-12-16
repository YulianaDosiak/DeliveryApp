using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;
using DeliveryWebApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DeliveryWebApp.Pages.Customers
{
    public class DeleteModel : PageModel
    {
        private readonly DatabaseService _db;
        private readonly AppDbContext _context;

        public Customer Customer { get; set; }
        public int OrderCount { get; set; }

        public DeleteModel(DatabaseService db, AppDbContext context)
        {
            _db = db;
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Customer = await _context.Customers.FindAsync(id);

            if (Customer == null) return RedirectToPage("./Index");

            OrderCount = await _context.Orders.CountAsync(o => o.CustomerId == id);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("./Index");
        }
    }
}
