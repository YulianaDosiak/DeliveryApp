using System;

namespace DeliveryWebApp.Models
{
    public class Delivery
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int WarehouseId { get; set; }
        public int? CourierId { get; set; }
        public DateTime DeliveryDate { get; set; }
        public decimal DistanceKm { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}