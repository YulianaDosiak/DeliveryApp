using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace DeliveryWebApp.Pages.Deliveries
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["OrderId"] = new SelectList(_context.Orders, "Id", "Id");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "Id", "Name");
            ViewData["CourierId"] = new SelectList(_context.Couriers, "Id", "Name");
            return Page();
        }

        [BindProperty]
        public Delivery Delivery { get; set; } = default!;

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

            _context.Deliveries.Add(Delivery);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}