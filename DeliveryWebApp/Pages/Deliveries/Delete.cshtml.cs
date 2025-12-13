using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using System.Threading.Tasks;

namespace DeliveryWebApp.Pages.Deliveries
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Delivery Delivery { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var delivery = await _context.Deliveries
                .Include(d => d.Order)
                .Include(d => d.Warehouse)
                .Include(d => d.Courier)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (delivery == null) return NotFound();

            Delivery = delivery;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();

            var delivery = await _context.Deliveries.FindAsync(id);

            if (delivery != null)
            {
                _context.Deliveries.Remove(delivery);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}