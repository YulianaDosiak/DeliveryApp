using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;

namespace DeliveryWebApp.Pages.Products
{
    public class CreateModel : PageModel
    {
        private readonly DatabaseService _db;
        [BindProperty] public Product Product { get; set; } = new();

        public CreateModel(DatabaseService db) => _db = db;

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();

            if (_db.ProductExists(Product.Name))
            {
                ModelState.AddModelError("Product.Name", "Product already exists!");
                return Page();
            }

            _db.CreateProduct(Product);
            return RedirectToPage("./Index");
        }
    }
}