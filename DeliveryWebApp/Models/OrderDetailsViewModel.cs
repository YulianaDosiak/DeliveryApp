using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeliveryWebApp.Models
{
    public class OrderDetailsViewModel
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string OrderStatus { get; set; } = string.Empty; 
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;

    }
}