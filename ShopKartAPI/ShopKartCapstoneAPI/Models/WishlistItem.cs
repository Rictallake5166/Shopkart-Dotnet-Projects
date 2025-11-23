namespace ShopKartCapstoneAPI.Models
{
    public class WishlistItem
    {
        public int WishlistItemId { get; set; }
        public int WishlistId { get; set; }
        public int ProductId { get; set; }
        public Wishlist Wishlist { get; set; } // Navigation property
        public Product Product { get; set; } // Navigation property
    }
}
