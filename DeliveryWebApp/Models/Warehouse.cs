using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeliveryWebApp.Models
{
    [Table("warehouses")]
    public class Warehouse
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter the name of the warehouse")]
        [Display(Name = "Warehouse Name")]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter the address")]
        [Column("address")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required!")]
        [RegularExpression(@"^\d+$", ErrorMessage = "The phone number must contain only numbers.")]
        [Display(Name = "Phone Number")]
        [Column("phone")]
        public string Phone { get; set; } = string.Empty;
    }
}