using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DeliveryWebApp.Pages.Deliveries
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Delivery> Deliveries { get; set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Deliveries != null)
            {
                Deliveries = await _context.Deliveries
                    .Include(d => d.Warehouse)
                    .Include(d => d.Courier)
                    .Include(d => d.Order)
                    .ToListAsync();
            }
        }
    }
}