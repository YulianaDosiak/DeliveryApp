using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DeliveryWebApp.Data;
using DeliveryWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliveryWebApp.Pages.Orders
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<OrderDetailsViewModel> Orders { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? StatusFilter { get; set; }

        public SelectList StatusList { get; set; }
   

        [BindProperty(SupportsGet = true)]
        public int PageIndex { get; set; } = 1;

        public int TotalPages { get; set; }

        public async Task OnGetAsync()
        {
            var statuses = Enum.GetValues(typeof(OrderStatus))
                               .Cast<OrderStatus>()
                               .Select(s => s.ToString())
                               .ToList();

            StatusList = new SelectList(statuses);

            const int pageSize = 10;

            IQueryable<OrderDetailsViewModel> query =
                _context.OrderDetailsReport.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(SearchString))
            {
                query = query.Where(o =>
                    o.CustomerName.ToLower().Contains(SearchString.ToLower()));
            }
            if (!string.IsNullOrWhiteSpace(StatusFilter))
            {
                query = query.Where(o => o.OrderStatus == StatusFilter);
            }

            int totalCount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            if (PageIndex < 1) PageIndex = 1;
            if (PageIndex > TotalPages && TotalPages > 0)
                PageIndex = TotalPages;

            Orders = await query
                .OrderByDescending(o => o.OrderDate)
                .Skip((PageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}