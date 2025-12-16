using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;
using System.Threading.Tasks;
using System.Linq;
using DeliveryWebApp.Data;

namespace DeliveryWebApp.Pages.Customers
{
    public class CreateModel : PageModel
    {
        private readonly DatabaseService _db;
        private readonly AppDbContext _context;

        [BindProperty]
        public Customer Customer { get; set; } = new();

        public CreateModel(DatabaseService db, AppDbContext context)
        {
            _db = db;
            _context = context;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var exists = _context.Customers.Any(c => c.Phone == Customer.Phone);
            if (exists)
            {
                ModelState.AddModelError("Customer.Phone", "A client with such a phone already exists!");
                return Page();
            }

            await _db.CreateCustomerAsync(Customer);
            return RedirectToPage("Index");
        }
    }
}