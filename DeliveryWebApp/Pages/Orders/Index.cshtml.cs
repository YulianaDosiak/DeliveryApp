using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;

namespace DeliveryWebApp.Pages.Orders
{
    public class IndexModel : PageModel
    {
        private readonly DatabaseService _db;
        public List<Order> Orders { get; set; } = new();
        public IndexModel(DatabaseService db) => _db = db;

        public void OnGet() => Orders = _db.GetAllOrdersWithDetails(); // Метод з JOIN

        public IActionResult OnPostDelete(int id)
        {
            _db.DeleteOrder(id);
            return RedirectToPage();
        }
    }
}