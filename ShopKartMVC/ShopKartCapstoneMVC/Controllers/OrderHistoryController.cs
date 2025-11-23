using Microsoft.AspNetCore.Mvc;
using ShopKartCapstoneMVC.Areas;
using Microsoft.AspNetCore.Identity;
using ShopKartCapstoneMVC.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ShopKartCapstoneMVC.Areas.Identity.Data;
using System;

namespace ShopKartCapstoneMVC.Controllers
{
    [Authorize]
    public class OrderHistoryController : Controller
    {
        private readonly Idendbcontext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderHistoryController(Idendbcontext dbContext, UserManager<ApplicationUser> userManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }
        public IActionResult Index()
        {

            var user = _userManager.GetUserAsync(User).Result;
            var orderHistory = _dbContext.Orders
                                .Where(o => o.UserId == user.Id)
                                .Include(o => o.OrderItems)
                                .ThenInclude(oi => oi.Product)
                                .OrderByDescending(o => o.OrderDate).ToList();
            return View("Index",orderHistory);
         
        }
    }
}

