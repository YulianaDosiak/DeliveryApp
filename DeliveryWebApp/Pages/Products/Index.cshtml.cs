using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Services;
using DeliveryWebApp.Models;
using System.Collections.Generic;

namespace DeliveryWebApp.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly DatabaseService _db;

        public IndexModel(DatabaseService db) => _db = db;

        public List<Product> Products { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string SearchString { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public int PageIndex { get; set; } = 1;

        public int TotalPages { get; set; }

        public void OnGet()
        {
            int pageSize = 10;
            int totalCount = _db.GetTotalProductsCount(SearchString);
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            Products = _db.GetProducts(SearchString, null, PageIndex, pageSize);
        }

        public IActionResult OnPostDelete(int id)
        {
            _db.DeleteProduct(id);
            return RedirectToPage();
        }
    }
}