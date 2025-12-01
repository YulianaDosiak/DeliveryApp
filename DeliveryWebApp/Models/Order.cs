using System.ComponentModel.DataAnnotations;

namespace DeliveryWebApp.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; } 
        public int? CourierId { get; set; }

        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Pending";

        // не для бази 
        public string? CustomerName { get; set; }
        public string? CourierName { get; set; }
    }
}