using DeliveryWebApp.Models;
using DeliveryWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DeliveryWebApp.Pages.Products
{
    public class DeleteModel : PageModel
    {
        private readonly DatabaseService _db;

        [BindProperty]
        public Product Product { get; set; } = new();

        public DeleteModel(DatabaseService db)
        {
            _db = db;
        }

        public IActionResult OnGet(int id)
        {
            var product = _db.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            Product = product;
            return Page();
        }

        public IActionResult OnPost(int id)
        {
            _db.DeleteProduct(id);
            return RedirectToPage("./Index");
        }
    }
}