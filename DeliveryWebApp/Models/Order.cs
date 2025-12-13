using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeliveryWebApp.Models
{
    [Table("orders")]
    public class Order
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Column("courier_id")]
        public int? CourierId { get; set; }

        [Column("order_date")]
        public DateTime OrderDate { get; set; }

        [Column("status")]
        public string Status { get; set; } = "Pending";

        [NotMapped]
        public string CustomerName { get; set; } = string.Empty;

        [NotMapped]
        public string CourierName { get; set; } = string.Empty;

        [NotMapped]
        public decimal TotalAmount { get; set; }
    }
}