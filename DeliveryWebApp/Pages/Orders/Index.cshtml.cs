using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;

namespace DeliveryWebApp.Pages.Orders
{
    public class IndexModel : PageModel
    {
        private readonly DatabaseService _db;

        public IndexModel(DatabaseService db) => _db = db;

        public List<Order> Orders { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int PageIndex { get; set; } = 1;
        public int TotalPages { get; set; }

        public void OnGet()
        {
            int pageSize = 10;
            int totalCount = _db.GetTotalOrdersCount();
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            Orders = _db.GetOrdersWithDetails(PageIndex, pageSize);
        }

        public IActionResult OnPostDelete(int id)
        {
            _db.DeleteOrder(id);
            return RedirectToPage();
        }
    }
}