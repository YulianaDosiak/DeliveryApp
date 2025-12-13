using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DeliveryWebApp.Services;
using DeliveryWebApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace DeliveryWebApp.Pages.Orders
{
    public class DetailsModel : PageModel
    {
        private readonly DatabaseService _db;
        public DetailsModel(DatabaseService db) => _db = db;

        public Order Order { get; set; }
        public List<OrderDetailInfo> OrderItems { get; set; }

        // Для додавання нового товару
        [BindProperty] public int NewProductId { get; set; }
        [BindProperty] public int NewQuantity { get; set; } = 1;
        public List<SelectListItem> ProductList { get; set; }

        public IActionResult OnGet(int id)
        {
            Order = _db.GetOrderById(id);
            if (Order == null) return NotFound();

            OrderItems = _db.GetOrderItems(id);

            ProductList = _db.GetAllProducts()
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = $"{p.Name} ({p.Price:C})" })
                .ToList();

            return Page();
        }

        public IActionResult OnPostAddProduct(int id)
        {
            if (NewProductId > 0 && NewQuantity > 0)
            {
                _db.AddOrderItem(id, NewProductId, NewQuantity);
            }
            return RedirectToPage(new { id = id });
        }
    }
}