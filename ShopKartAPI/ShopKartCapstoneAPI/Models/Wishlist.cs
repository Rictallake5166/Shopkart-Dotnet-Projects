namespace ShopKartCapstoneAPI.Models
{
    public class Wishlist
    { 
        public int WishlistId { get; set; }
        public int UserId { get; set; }
        public ApplicationUser User { get; set; } // Navigation property
        public List<WishlistItem> WishlistItems { get; set; } // Navigation property
        
    }
}
