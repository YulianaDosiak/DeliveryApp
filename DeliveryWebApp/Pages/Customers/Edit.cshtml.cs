using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;

namespace DeliveryWebApp.Pages.Customers
{
    public class EditModel : PageModel
    {
        private readonly DatabaseService _db;

        [BindProperty]
        public Customer Customer { get; set; } = new();

        public EditModel(DatabaseService db) => _db = db;

        public IActionResult OnGet(int id)
        {
            Customer = _db.GetCustomerById(id);
            if (Customer == null)
            {
                return RedirectToPage("./Index");
            }
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();

            _db.UpdateCustomer(Customer);

            return RedirectToPage("./Index");
        }
    }
}