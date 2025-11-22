using DeliveryWebApp.Models;
using DeliveryWebApp.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DeliveryWebApp.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly DatabaseService _db;
        public List<Product> Products { get; set; } = new();

        public IndexModel(DatabaseService db)
        {
            _db = db;
        }

        public void OnGet()
        {
            Products = _db.GetAllProducts();
        }
    }
}