using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using DeliveryWebApp.Services;
using DeliveryWebApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace DeliveryWebApp.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly DatabaseService _db;
        public CreateModel(DatabaseService db) => _db = db;

        [BindProperty] public int CustomerId { get; set; }
        [BindProperty] public int? CourierId { get; set; } // Додано кур'єра (може бути пустим)
        [BindProperty] public int ProductId { get; set; }
        [BindProperty] public int Quantity { get; set; } = 1;

        public List<SelectListItem> CustomerList { get; set; }
        public List<SelectListItem> ProductList { get; set; }
        public List<SelectListItem> CourierList { get; set; } // Список кур'єрів

        public void OnGet()
        {
            CustomerList = _db.GetAllCustomers()
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = $"{c.Name} ({c.Phone})" })
                .ToList();

            ProductList = _db.GetAllProducts()
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = $"{p.Name} - {p.Price:C}" })
                .ToList();

            // Завантажуємо кур'єрів
            CourierList = _db.GetAllCouriers()
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();
        }

        public IActionResult OnPost()
        {
            if (CustomerId == 0 || ProductId == 0 || Quantity <= 0)
            {
                ModelState.AddModelError("", "Please check your input.");
                OnGet();
                return Page();
            }

            var order = new Order { CustomerId = CustomerId, CourierId = CourierId, Status = "Pending" };

            var items = new List<OrderItem>
            {
                new OrderItem { ProductId = ProductId, Quantity = Quantity }
            };

            _db.CreateOrderWithTransaction(order, items);

            return RedirectToPage("./Index");
        }
    }
}