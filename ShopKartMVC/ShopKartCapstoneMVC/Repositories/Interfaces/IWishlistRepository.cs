using ShopKartCapstoneMVC.Models;

namespace ShopKartCapstoneMVC.Repositories.Interfaces
{
    public interface IWishlistRepository
    {
        Task<bool> AddItem(int productId);
        Task<bool> RemoveItem(int productId);
        Task<Wishlist> GetUserCart();
        Task<int> GetCartItemCount(string userId = "");
        Task<Wishlist> GetCart(string userId);
    }
}
