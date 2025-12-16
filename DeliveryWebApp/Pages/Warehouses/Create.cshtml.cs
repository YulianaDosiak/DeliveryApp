using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DeliveryWebApp.Pages.Warehouses
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Warehouse Warehouse { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            bool exists = await _context.Warehouses.AnyAsync(w => w.Name == Warehouse.Name);
            if (exists)
            {
                ModelState.AddModelError("Warehouse.Name", "Warehouse with this name already exists!");
                return Page();
            }

            _context.Warehouses.Add(Warehouse);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}