using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DeliveryWebApp.Services;
using DeliveryWebApp.Models;
using System.Linq;
using System.Collections.Generic;

namespace DeliveryWebApp.Pages.Orders
{
    public class EditModel : PageModel
    {
        private readonly DatabaseService _db;
        public EditModel(DatabaseService db) => _db = db;

        [BindProperty]
        public Order Order { get; set; }

        public List<SelectListItem> CourierList { get; set; }
        public List<SelectListItem> StatusList { get; set; }

        public IActionResult OnGet(int id)
        {
            Order = _db.GetOrderById(id);
            if (Order == null) return NotFound();

            CourierList = _db.GetAllCouriers()
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            StatusList = new List<SelectListItem>
            {
                new SelectListItem("Pending", "Pending"),
                new SelectListItem("Cooking", "Cooking"),
                new SelectListItem("Delivering", "Delivering"),
                new SelectListItem("Completed", "Completed"),
                new SelectListItem("Canceled", "Canceled")
            };

            return Page();
        }

        public IActionResult OnPost()
        {
            _db.UpdateOrder(Order);
            return RedirectToPage("./Index");
        }
    }
}