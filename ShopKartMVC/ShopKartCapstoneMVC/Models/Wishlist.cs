using ShopKartCapstoneMVC.Areas.Identity.Data;

namespace ShopKartCapstoneMVC.Models
{
    public class Wishlist
    {
        public int WishlistId { get; set; }
        public string UserId { get; set; }
        public List<WishlistItem> WishlistItems { get; set; } // Navigation property
    }
}
