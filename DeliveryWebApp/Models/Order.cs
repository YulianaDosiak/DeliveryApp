using System;
using System.ComponentModel.DataAnnotations;

namespace DeliveryWebApp.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a customer")]
        public int CustomerId { get; set; }

        public int? CourierId { get; set; }

        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Pending";

        public string? CustomerName { get; set; }
        public string? CourierName { get; set; }

        public decimal TotalAmount { get; set; }
    }

    public class OrderDetailInfo
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}