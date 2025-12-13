using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;

namespace DeliveryWebApp.Pages.Orders
{
    public class EditModel : PageModel
    {
        private readonly DatabaseService _db;

        [BindProperty]
        public Order Order { get; set; }

        public SelectList CourierList { get; set; }

        public EditModel(DatabaseService db)
        {
            _db = db;
        }

        public IActionResult OnGet(int id)
        {
            Order = _db.GetOrderById(id);

            if (Order == null)
            {
                return RedirectToPage("./Index");
            }

            CourierList = new SelectList(_db.GetAllCouriers(), "Id", "Name");
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                CourierList = new SelectList(_db.GetAllCouriers(), "Id", "Name");
                return Page();
            }

            _db.UpdateOrder(Order);
            return RedirectToPage("./Index");
        }
    }
}