using System.ComponentModel.DataAnnotations.Schema;

namespace DeliveryWebApp.Models
{
    public class ProductSalesViewModel
    {
        public string ProductName { get; set; }
        public long TimesOrdered { get; set; }
        public long TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}