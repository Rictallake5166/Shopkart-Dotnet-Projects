using System.ComponentModel.DataAnnotations;

namespace ShopKartCapstoneMVC.Models
{
    public class WishlistItem
    {
        public int WishlistItemId { get; set; }

        [Required]
        public int WishlistId { get; set; }

        [Required]
        public int ProductId { get; set; }
        
        [Required]
        public decimal UnitPrice { get; set; }
        public Wishlist Wishlist { get; set; } // Navigation property
        public Product Product { get; set; } // Navigation property
    }
}
