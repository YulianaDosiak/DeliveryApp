using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DeliveryWebApp.Pages.Products
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            bool exists = await _context.Products.AnyAsync(p => p.Name == Product.Name);
            if (exists)
            {
                ModelState.AddModelError("Product.Name", "Product already exists!");
                return Page();
            }

            _context.Products.Add(Product);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}