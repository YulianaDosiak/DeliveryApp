using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Services;
using DeliveryWebApp.Models;

namespace DeliveryWebApp.Pages.Payments
{
    public class DeleteModel : PageModel
    {
        private readonly DatabaseService _db;

        public DeleteModel(DatabaseService db) => _db = db;

        [BindProperty]
        public Payment Payment { get; set; } = default!;

        public IActionResult OnGet(int id)
        {
            var payment = _db.GetPaymentById(id);
            if (payment == null)
            {
                return NotFound();
            }
            Payment = payment;
            return Page();
        }

        public IActionResult OnPost(int id)
        {
            _db.DeletePayment(id);
            return RedirectToPage("./Index");
        }
    }
}