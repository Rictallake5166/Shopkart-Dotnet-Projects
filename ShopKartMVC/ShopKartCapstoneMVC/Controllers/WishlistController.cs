using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopKartCapstoneMVC.Repositories.Interfaces;

namespace ShopKartCapstoneMVC.Controllers
{
    [Authorize]
    public class WishlistController : Controller
    {
        private readonly IWishlistRepository _wishListRepo;

        public WishlistController(IWishlistRepository wishListRepo)
        {
            _wishListRepo = wishListRepo;
        }

        public async Task<IActionResult> AddItem(int productId)
        {
            var cartCount = await _wishListRepo.AddItem(productId);
            return RedirectToAction("GetUserCart");
        }

        public async Task<IActionResult> RemoveItem(int productId)
        {
            var cartCount = await _wishListRepo.RemoveItem(productId);
            return RedirectToAction("GetUserCart");
        }
        public async Task<IActionResult> GetUserCart()
        {
            var list = await _wishListRepo.GetUserCart();
            return View(list);
        }

        public async Task<IActionResult> GetTotalItemInCart()
        {
            int wishItem = await _wishListRepo.GetCartItemCount();
            return Ok(wishItem);
        }
    }
}
