using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace DeliveryWebApp.Pages.Customers
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context) => _context = context;

        [BindProperty]
        public Customer Customer { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Customer = await _context.Customers.FindAsync(id);

            if (Customer == null)
            {
                return RedirectToPage("./Index");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            bool phoneExists = await _context.Customers
                .AnyAsync(c => c.Phone == Customer.Phone && c.Id != Customer.Id);

            if (phoneExists)
            {
                ModelState.AddModelError("Customer.Phone", "This phone number is already taken by another customer.");
                return Page();
            }

            _context.Attach(Customer).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Customers.Any(e => e.Id == Customer.Id)) return NotFound();
                else throw;
            }

            return RedirectToPage("./Index");
        }
    }
}