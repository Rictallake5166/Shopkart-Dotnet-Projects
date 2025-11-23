using ShopKartCapstoneAPI.Models;

namespace ShopKartCapstoneAPI.Repositories.Interfaces
{
    public interface IWishlistRepository
    {
        Wishlist GetWishlistByUserId(int userId);
        IEnumerable<WishlistItem> GetWishlistItemsByUserId(int userId);
        void AddProductToWishlist(int userId, int productId);
        void RemoveProductFromWishlist(int userId, int productId);
    }
}
