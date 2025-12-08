using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;

namespace DeliveryWebApp.Pages.Customers
{
    public class IndexModel : PageModel
    {
        private readonly DatabaseService _db;
        public List<Customer> Customers { get; set; } = new();

        public IndexModel(DatabaseService db) => _db = db;

        public void OnGet() => Customers = _db.GetAllCustomers();

        public IActionResult OnPostDelete(int id)
        {
            _db.DeleteCustomer(id);
            return RedirectToPage();
        }
    }
}