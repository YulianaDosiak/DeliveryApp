using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeliveryWebApp.Models
{
    [Table("payments")]
    public class Payment
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("order_id")]
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        [Column("amount")]
        public decimal Amount { get; set; }

        [Column("method")]
        public string Method { get; set; } = "Cash";

        [Column("status")]
        public string Status { get; set; } = "Pending";

        [Column("payment_date")]
        public DateTime PaymentDate { get; set; }
    }
}