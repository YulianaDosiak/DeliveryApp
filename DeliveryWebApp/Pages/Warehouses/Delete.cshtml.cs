using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;

namespace DeliveryWebApp.Pages.Warehouses
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;
        public DeleteModel(AppDbContext context) => _context = context;

        [BindProperty]
        public Warehouse Warehouse { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);
            if (warehouse == null) return NotFound();
            Warehouse = warehouse;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);
            if (warehouse != null)
            {
                _context.Warehouses.Remove(warehouse);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("./Index");
        }
    }
}