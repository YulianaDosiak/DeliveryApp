using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Services;
using DeliveryWebApp.Models;

namespace DeliveryWebApp.Pages.Orders
{
    public class DeleteModel : PageModel
    {
        private readonly DatabaseService _db;
        public DeleteModel(DatabaseService db) => _db = db;

        [BindProperty]
        public Order Order { get; set; }

        public IActionResult OnGet(int id)
        {
            Order = _db.GetOrderById(id);
            if (Order == null) return NotFound();
            return Page();
        }

        public IActionResult OnPost(int id)
        {
            _db.DeleteOrder(id);
            return RedirectToPage("./Index");
        }
    }
}