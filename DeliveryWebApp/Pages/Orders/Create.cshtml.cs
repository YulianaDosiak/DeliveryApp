using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;

namespace DeliveryWebApp.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly DatabaseService _db;
        [BindProperty] public Order Order { get; set; } = new();
        public SelectList CustomerList { get; set; }
        public SelectList CourierList { get; set; }

        public CreateModel(DatabaseService db) => _db = db;

        public void OnGet()
        {
            var customers = _db.GetAllCustomers();
            var couriers = _db.GetAllCouriers();
            CustomerList = new SelectList(customers, "Id", "Name");
            CourierList = new SelectList(couriers, "Id", "Name");
        }

        public IActionResult OnPost()
        {
            if (Order.CustomerId == 0)
            {
                ModelState.AddModelError("Order.CustomerId", "Please select a customer!");
            }
            if (!ModelState.IsValid)
            {
                OnGet(); // Reload lists
                return Page();
            }
            _db.CreateOrder(Order);
            return RedirectToPage("Index");
        }
    }
}