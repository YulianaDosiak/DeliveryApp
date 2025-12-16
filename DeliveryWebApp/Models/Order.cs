using System;
using System.Collections.Generic;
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
        public Customer? Customer { get; set; }

        [Column("courier_id")]
        public int? CourierId { get; set; }
        public Courier? Courier { get; set; }

        [Column("order_date")]
        public DateTime OrderDate { get; set; }

        [Column("status")]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public List<OrderItem> OrderItems { get; set; } = new();

        [NotMapped]
        public string CustomerName => Customer?.Name ?? "Unknown";

        [NotMapped]
        public string CourierName => Courier?.Name ?? "Not Assigned";

        [NotMapped]
        public decimal TotalAmount { get; set; }
    }
}