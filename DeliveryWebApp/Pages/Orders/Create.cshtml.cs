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

        [BindProperty]
        public Order Order { get; set; } = new();

        public SelectList CustomerList { get; set; }
        public SelectList CourierList { get; set; }

        public CreateModel(DatabaseService db)
        {
            _db = db;
        }

        public void OnGet()
        {
            CustomerList = new SelectList(_db.GetAllCustomers(), "Id", "Name");
            CourierList = new SelectList(_db.GetAllCouriers(), "Id", "Name");
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                OnGet();
                return Page();
            }

            _db.CreateOrder(Order);

            int newOrderId = _db.GetLastOrderId();

            return RedirectToPage("Details", new { id = newOrderId });
        }
    }
}