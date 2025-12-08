using System.ComponentModel.DataAnnotations;

namespace DeliveryWebApp.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; } // Foreign Key

        public int? CourierId { get; set; } // Foreign Key (nullable)

        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Pending";

        //not in DB
        public string? CustomerName { get; set; }
        public string? CourierName { get; set; }
    }
}