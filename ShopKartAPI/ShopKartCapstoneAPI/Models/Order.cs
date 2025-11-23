using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ShopKartCapstoneAPI.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]

        public int UserId { get; set; }

        [ForeignKey("UserId")]

        public ApplicationUser User { get; set; }

        [Required]

        public DateTime OrderDate { get; set; }

        [Required]

        public decimal TotalPrice { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
