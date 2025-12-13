using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using System.Linq;
using System.Threading.Tasks;

namespace DeliveryWebApp.Pages.Warehouses
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Warehouse Warehouse { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var warehouse = await _context.Warehouses.FirstOrDefaultAsync(m => m.Id == id);
            if (warehouse == null) return NotFound();

            Warehouse = warehouse;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (_context.Warehouses.Any(w => w.Name == Warehouse.Name && w.Id != Warehouse.Id))
            {
                ModelState.AddModelError("Warehouse.Name", "A warehouse with that name already exists!");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Warehouse).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Warehouses.Any(e => e.Id == Warehouse.Id)) return NotFound();
                else throw;
            }

            return RedirectToPage("./Index");
        }
    }
}