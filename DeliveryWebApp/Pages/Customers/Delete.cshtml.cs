using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;

namespace DeliveryWebApp.Pages.Customers
{
    public class DeleteModel : PageModel
    {
        private readonly DatabaseService _db;

        public Customer Customer { get; set; }
        public int OrderCount { get; set; }

        public DeleteModel(DatabaseService db) => _db = db;

        public IActionResult OnGet(int id)
        {
            Customer = _db.GetCustomerById(id);
            if (Customer == null) return RedirectToPage("./Index");

            OrderCount = _db.GetCustomerOrderCount(id);
            return Page();
        }

        public IActionResult OnPost(int id)
        {
            _db.DeleteCustomer(id);
            return RedirectToPage("./Index");
        }
    }
}