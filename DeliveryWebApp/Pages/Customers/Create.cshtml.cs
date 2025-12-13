using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;

namespace DeliveryWebApp.Pages.Customers
{
    public class CreateModel : PageModel
    {
        private readonly DatabaseService _db;
        [BindProperty] public Customer Customer { get; set; } = new();
        public CreateModel(DatabaseService db) => _db = db;
        public void OnGet() { }
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid) return Page();

            if (_db.CustomerExists(Customer.Phone))
            {
                ModelState.AddModelError("Customer.Phone", "A client with such a phone already exists!");
                return Page();
            }

            _db.CreateCustomer(Customer);
            return RedirectToPage("Index");
        }


    }
}