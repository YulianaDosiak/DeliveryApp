using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Services;
using DeliveryWebApp.Models;

namespace DeliveryWebApp.Pages.Payments
{
    public class IndexModel : PageModel
    {
        private readonly DatabaseService _db;
        public List<Payment> Payments { get; set; } = new();

        public IndexModel(DatabaseService db) => _db = db;

        public void OnGet()
        {
            Payments = _db.GetAllPayments();
        }

        public IActionResult OnPostPay(int orderId)
        {
            _db.PayOrder(orderId, "Card");
            return RedirectToPage();
        }
    }
}