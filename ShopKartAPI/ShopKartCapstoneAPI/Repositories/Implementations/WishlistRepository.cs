using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopKartCapstoneAPI.DBCONTEXT;
using ShopKartCapstoneAPI.Models;
using ShopKartCapstoneAPI.Repositories.Interfaces;

namespace ShopKartCapstoneAPI.Repositories.Implementations
{
    public class WishlistRepository:IWishlistRepository
    {
        private readonly Appdbcontext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public WishlistRepository(Appdbcontext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Wishlist GetWishlistByUserId(int userId)
        {
            return _context.Wishlists.FirstOrDefault(w => w.UserId == userId);
        }

        public IEnumerable<WishlistItem> GetWishlistItemsByUserId(int userId)
        {
            var wishlist = _context.Wishlists.Include(w => w.WishlistItems)
                                              .FirstOrDefault(w => w.UserId == userId);
            return wishlist?.WishlistItems ?? new List<WishlistItem>();
        }

        public async void AddProductToWishlist(int userId, int productId)
        {
            var wishlist = _context.Wishlists.Include(w => w.WishlistItems)
                                              .FirstOrDefault(w => w.UserId == userId);
            if (wishlist == null)
            {
                wishlist = new Wishlist { UserId = userId };
                _context.Wishlists.Add(wishlist);
            }

            if (!wishlist.WishlistItems.Any(wi => wi.ProductId == productId))
            {
                wishlist.WishlistItems.Add(new WishlistItem { ProductId = productId });
            }
            await _context.SaveChangesAsync();
        }

        public async void RemoveProductFromWishlist(int userId, int productId)
        {
            var wishlist = _context.Wishlists.Include(w => w.WishlistItems)
                                              .FirstOrDefault(w => w.UserId == userId);
            if (wishlist != null)
            {
                var wishlistItem = wishlist.WishlistItems.FirstOrDefault(wi => wi.ProductId == productId);
                if (wishlistItem != null)
                {
                    wishlist.WishlistItems.Remove(wishlistItem);
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}
