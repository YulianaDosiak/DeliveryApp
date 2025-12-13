using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace DeliveryWebApp.Pages.Deliveries
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Delivery Delivery { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var delivery = await _context.Deliveries.FirstOrDefaultAsync(m => m.Id == id);
            if (delivery == null) return NotFound();

            Delivery = delivery;

            ViewData["OrderId"] = new SelectList(_context.Orders, "Id", "Id");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "Id", "Name");
            ViewData["CourierId"] = new SelectList(_context.Couriers, "Id", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["OrderId"] = new SelectList(_context.Orders, "Id", "Id");
                ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "Id", "Name");
                ViewData["CourierId"] = new SelectList(_context.Couriers, "Id", "Name");
                return Page();
            }

            Delivery.DeliveryDate = DateTime.SpecifyKind(Delivery.DeliveryDate, DateTimeKind.Utc);

            _context.Attach(Delivery).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Deliveries.Any(e => e.Id == Delivery.Id)) return NotFound();
                else throw;
            }

            return RedirectToPage("./Index");
        }
    }
}