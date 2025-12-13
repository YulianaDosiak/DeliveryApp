using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;

namespace DeliveryWebApp.Pages.Warehouses
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Warehouse> Warehouses { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Warehouses = await _context.Warehouses.ToListAsync();
        }
    }
}