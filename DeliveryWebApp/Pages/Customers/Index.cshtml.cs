using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;

namespace DeliveryWebApp.Pages.Customers
{
    public class IndexModel : PageModel
    {
        private readonly DatabaseService _db;

        public IndexModel(DatabaseService db) => _db = db;

        public List<Customer> Customers { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageIndex { get; set; } = 1;
        public int TotalPages { get; set; }

        public void OnGet()
        {
            int pageSize = 10;

            int totalCount = _db.GetTotalCustomersCount(SearchString);
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            Customers = _db.GetCustomers(SearchString, PageIndex, pageSize);
        }
    }
}