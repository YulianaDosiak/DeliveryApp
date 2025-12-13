using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;

namespace DeliveryWebApp.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly DatabaseService _db;

        public IndexModel(DatabaseService db) => _db = db;

        public List<Product> Products { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string SearchString { get; set; }
        [BindProperty(SupportsGet = true)]
        public int PageIndex { get; set; } = 1;
        public int TotalPages { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? MaxPrice { get; set; } 

        public void OnGet()
        {
            int pageSize = 10;
            Products = _db.GetProducts(SearchString, MaxPrice, PageIndex, pageSize);
        }
    }
}