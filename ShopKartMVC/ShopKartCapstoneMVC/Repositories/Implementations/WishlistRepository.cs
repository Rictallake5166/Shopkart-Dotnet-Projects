using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopKartCapstoneMVC.Areas.Identity;
using Microsoft.IdentityModel.Tokens;
using ShopKartCapstoneMVC.Models;
using System.Web;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using ShopKartCapstoneMVC.Areas.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ShopKartCapstoneMVC.Migrations;
using ShopKartCapstoneMVC.Repositories.Interfaces;

namespace ShopKart.Repository
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly Idendbcontext _db;
        //private readonly IHttpContextAccessor _httpContextAccessor;
        //private readonly UserManager<IdentityUser> _userManager;
        private readonly HttpContext _httpContext;

        //constructor for initializing dependencies
        public WishlistRepository(Idendbcontext db, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpContext = httpContextAccessor.HttpContext;
           
        }

        //Method to add an item tp the wishlist 
        public async Task<bool> AddItem(int productId)
        {
            string userId = GetUserId();
            using var transaction = _db.Database.BeginTransaction();
            try
            {
                if (string.IsNullOrEmpty(userId))
                    throw new Exception("user is not logged-in");
                var cart = await GetCart(userId);
                if (cart is null)
                {
                    cart = new Wishlist
                    {
                        UserId = userId
                    };
                    _db.Wishlists.Add(cart);
                }
                _db.SaveChanges();
                // cart detail section
                var wishItem = _db.WishlistItems
                                  .FirstOrDefault(a => a.WishlistId == cart.WishlistId&& a.ProductId == productId);
                if (wishItem != null)
                {
                    return false;
                }
                else
                {
                    var product = _db.Products.Find(productId);
                    wishItem = new WishlistItem
                    {
                        ProductId = productId,
                        WishlistId = cart.WishlistId,
                        UnitPrice = product.Price  // it is a new line after update
                    };
                    _db.WishlistItems.Add(wishItem);
                }
                _db.SaveChanges();
                transaction.Commit();
            }
            catch (Exception ex)
            {
            }
            return true;
        }

        //Method to remove an item from the wishlist
        public async Task<bool> RemoveItem(int productId)
        {
            //using var transaction = _db.Database.BeginTransaction();
            string userId = GetUserId();
            try
            {
                if (string.IsNullOrEmpty(userId))
                    throw new Exception("user is not logged-in");
                var list = await GetCart(userId);
                if (list is null)
                    throw new Exception("Invalid WishList");
                // WishList detail section
                var wishItem = _db.WishlistItems
                                  .FirstOrDefault(a => a.WishlistId == list.WishlistId && a.ProductId == productId);
                if (wishItem is null)
                    throw new Exception("Not items in WishList");
                else //if (wishItem.Quantity == 1)
                    _db.WishlistItems.Remove(wishItem);
                //else
                //    wishItem.Quantity = wishItem.Quantity - 1;
                _db.SaveChanges();
            }
            catch (Exception ex)
            {

            }
            var wishItemCount = await GetCartItemCount(userId);
            return true;
        }

        //Method to get User's Wishlist
        public async Task<Wishlist> GetUserCart()
        {
            var userId = GetUserId();
            if (userId == null)
                throw new Exception("Invalid userid");
            var wishList = await _db.Wishlists
                                  .Include(a => a.WishlistItems)
                                  .ThenInclude(a => a.Product)
                                  .ThenInclude(a => a.ProductCategory)
                                  .Where(a => a.UserId == userId).FirstOrDefaultAsync();
            return wishList;

        }

        //Method to get user's wishlist by user ID
        public async Task<Wishlist> GetCart(string userId)
        {
            var list = await _db.Wishlists.FirstOrDefaultAsync(x => x.UserId == userId);
            return list;
        }


        public async Task<int> GetCartItemCount(string userId = "")
        {
            if (string.IsNullOrEmpty(userId)) // updated line
            {
                userId = GetUserId();
            }
            var data = await (from cart in _db.Wishlists
                              join cartDetail in _db.WishlistItems
                              on cart.WishlistId equals cartDetail.WishlistId
                              where cart.UserId == userId // updated line
                              select new { cartDetail.WishlistId }
                        ).ToListAsync();
            return data.Count;
        }


        private string GetUserId()
        {
            ////var principal = _httpContextAccessor.HttpContext.User;
            //var manager = new UserManager<IdentityUser>(new UserStore<IdentityUser>(new idendbcontext()));
            //var user = manager.FindById(User.Identity.GetUserId());
            //ApplicationUser EmpUser = user;
            string userId = _httpContext.User.Identity.Name;

            return userId;
        }
    }
}