using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeliveryWebApp.Models
{
    [Table("deliveries")]
    public class Delivery
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("order_id")]
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        [Column("warehouse_id")]
        public int? WarehouseId { get; set; }
        public Warehouse? Warehouse { get; set; }

        [Column("courier_id")]
        public int? CourierId { get; set; }
        public Courier? Courier { get; set; }

        [Column("delivery_date")]
        [Required]
        [DataType(DataType.Date)]
        public DateTime DeliveryDate { get; set; }

        [Column("distance_km")]
        [Range(0, 10000, ErrorMessage = "Distance must be positive")]
        public decimal DistanceKm { get; set; }

        [Column("status")]
        public string Status { get; set; } = "In Transit";
    }
}