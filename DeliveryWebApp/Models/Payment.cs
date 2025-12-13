using System;

namespace DeliveryWebApp.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; } = "Cash";
        public string Status { get; set; } = "Pending";
        public DateTime PaymentDate { get; set; }
    }
}