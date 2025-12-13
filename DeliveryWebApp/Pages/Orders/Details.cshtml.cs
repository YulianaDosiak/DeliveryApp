using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering; // Для SelectList
using DeliveryWebApp.Models;
using DeliveryWebApp.Services;

namespace DeliveryWebApp.Pages.Orders
{
    public class DetailsModel : PageModel
    {
        private readonly DatabaseService _db;
        public DetailsModel(DatabaseService db) => _db = db;

        public Order CurrentOrder { get; set; }
        public List<OrderDetailInfo> Items { get; set; } = new();
        public SelectList ProductList { get; set; } // Список товарів

        // Властивості для форми додавання товару
        [BindProperty] public int NewProductId { get; set; }
        [BindProperty] public int NewQuantity { get; set; } = 1;

        public IActionResult OnGet(int id)
        {
            CurrentOrder = _db.GetOrderById(id);
            if (CurrentOrder == null) return RedirectToPage("./Index");

            Items = _db.GetOrderItems(id);

            // Завантажуємо список продуктів для випадаючого меню
            var products = _db.GetAllProducts();
            ProductList = new SelectList(products, "Id", "Name"); // Id - значення, Name - текст

            return Page();
        }

        // Обробник додавання товару
        public IActionResult OnPostAddItem(int orderId)
        {
            if (NewProductId > 0 && NewQuantity > 0)
            {
                _db.AddOrderItem(orderId, NewProductId, NewQuantity);
            }
            return RedirectToPage(new { id = orderId });
        }
    }
}