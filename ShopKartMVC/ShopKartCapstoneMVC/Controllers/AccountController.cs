using ShopKartCapstoneMVC.Areas.Identity.Data;
using System.Threading.Tasks;
using ShopKartCapstoneMVC.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using ShopKartCapstoneMVC.Areas.Identity.Data;
using ShopKartCapstoneMVC.Models.ViewModels;
using System.Security.Policy;
namespace ShopKartCapstoneMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        [Authorize] // Ensure user is logged in
        public async Task<IActionResult> EditProfile()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);
            var model = new EditProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Address = user.Address,
                PhoneNumber = user.PhoneNumber,
                Email = user.Email
            };
            return View(model);
        }

        [HttpPost]
        [Authorize] // Ensure user is logged in
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                var user = await _userManager.FindByIdAsync(userId);
                // Update user properties
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Address = model.Address;
                user.PhoneNumber = model.PhoneNumber;
                user.Email = model.Email;
                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    // Successful update, redirect to a success page or home
                    return RedirectToAction("Index", "Home");
                }
                // If update fails, handle errors
                ModelState.AddModelError(string.Empty, "Failed to update profile.");
            }
            // ModelState is not valid, return to the edit profile page
            return View(model);
        }


    }
}

