using DeliveryWebApp.Models;
using DeliveryWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DeliveryWebApp.Pages.Products
{
    public class EditModel : PageModel
    {
        private readonly DatabaseService _db;

        [BindProperty]
        public Product Product { get; set; } = new();

        public EditModel(DatabaseService db)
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

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _db.UpdateProduct(Product);
            return RedirectToPage("./Index");
        }
    }
}