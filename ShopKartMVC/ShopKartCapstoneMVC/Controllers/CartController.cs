using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ShopKartCapstoneMVC.Models;
using System.Linq;
using System.Security.Policy;
using ShopKartCapstoneMVC.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;

namespace ShopKartCapstoneMVC.Controllers
{

    [Authorize] //cart can only be accessed after logging in, so that we can associate each user with his own cart
    public class CartController : Controller
    {
        private readonly Idendbcontext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(Idendbcontext dbContext, UserManager<ApplicationUser> userManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }

        
        //Action method to add products to cart
        [HttpPost]
        [Route("AddToCart")]
        public ActionResult AddToCart(int productId, int quantity = 1)
        {
            var product = _dbContext.Products.FirstOrDefault(p => p.ProductId == productId);

            if (product != null && product.QuantityInStock >= quantity)
            {
                // Get the user ID of the logged-in user
                var user = _userManager.GetUserAsync(User).Result;

                var cart = _dbContext.Carts
                    .Include(c => c.CartItems)
                    .FirstOrDefault(c => c.UserId == user.Id);

                if (cart == null)
                {
                    cart = new Cart { UserId = user.Id };
                    _dbContext.Carts.Add(cart);
                    _dbContext.SaveChanges();
                }

                var existingCartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

                if (existingCartItem != null)
                {
                    existingCartItem.Quantity += quantity;
                }
                else
                {
                    var newCartItem = new CartItem
                    {
                        CartId = cart.CartId,
                        ProductId = productId,
                        Quantity = quantity
                    };
                    cart.CartItems.Add(newCartItem);
                }

                product.QuantityInStock -= quantity;
                _dbContext.SaveChanges();

                return RedirectToAction("ViewCart");
            }
            else
            {
                return View("Notfound");
            }
        }

        //Action method to return the cart of user
        public ActionResult ViewCart()
        {
            // Get the user ID of the logged-in user
            var user = _userManager.GetUserAsync(User).Result;

            var cart = _dbContext.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefault(c => c.UserId == user.Id);

            if (cart != null)
            {
                decimal totalPrice = cart.CartItems.Sum(ci => ci.Product.Price * ci.Quantity);
                ViewData["TotalPrice"] = totalPrice;
            }
            else
            {
                ViewData["TotalPrice"] = "0";
            }


            if (cart != null)
            {
                return View(cart.CartItems.ToList());
            }

            return View(new List<CartItem>());
        }

        //Action method to delete products from cart
        [HttpPost]
        [Route("DeleteFromCart")]
        public ActionResult DeleteFromCart(int productId)
        {
            // Get the user ID of the logged-in user
            var user = _userManager.GetUserAsync(User).Result;

            var cart = _dbContext.Carts
                .Include(c => c.CartItems)
                .FirstOrDefault(c => c.UserId == user.Id);

            if (cart != null)
            {
                var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

                if (cartItem != null)
                {
                    // Increment the product quantity in stock
                    var product = _dbContext.Products.FirstOrDefault(p => p.ProductId == productId);
                    if (product != null)
                    {
                        product.QuantityInStock += cartItem.Quantity;
                    }

                    // Remove the cart item
                    _dbContext.CartItems.Remove(cartItem);
                    _dbContext.SaveChanges();

                    ViewBag.SuccessMessage = "Product removed from cart";
                }
                else
                {
                    ViewBag.ErrorMessage = "Product not found in cart";
                }
            }
            else
            {
                ViewBag.ErrorMessage = "Cart not found for the user";
            }

            // Redirect to the ViewCart action to refresh the cart view
            return RedirectToAction("ViewCart");
        }

        //Action method for checkout action
        [HttpGet]
        [Route("Checkout")]
        public ActionResult Checkout()
        {
            // Get the user ID of the logged-in user
            var user = _userManager.GetUserAsync(User).Result;

            // Retrieve the user's cart
            var cart = _dbContext.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefault(c => c.UserId == user.Id);

            if (cart == null || cart.CartItems.Count == 0)
            {
                // Redirect to the cart or display an error message
                return RedirectToAction("ViewCart");
            }

            // Calculate the total price
            decimal totalPrice = cart.CartItems.Sum(ci => ci.Product.Price * ci.Quantity);



            // Display the checkout page with the total price and cart items
            ViewData["TotalPrice"] = totalPrice;
            ViewData["ShippingAddress"] = user.Address; // Initialize with an empty string
            return View(cart.CartItems.ToList());
        }

        //Action method for Payment 
        public ActionResult Payment()
        {
            return View();
        }

        //Action method to place orders
        public ActionResult OrderPlaced()
        {
            try
            {
                // Get the user ID of the logged-in user
                var user = _userManager.GetUserAsync(User).Result;

                // Retrieve the user's cart
                var cart = _dbContext.Carts
                    .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                    .FirstOrDefault(c => c.UserId == user.Id);

                if (cart == null || cart.CartItems.Count == 0)
                {
                    // Redirect to the cart or display an error message
                    return RedirectToAction("ViewCart");
                }

                decimal totalPrice = cart.CartItems.Sum(ci => ci.Product.Price * ci.Quantity);

                var order = new Order
                {
                    UserId = user.Id,
                    TotalPrice = totalPrice,
                    OrderDate = DateTime.Now
                };
                _dbContext.Orders.Add(order);
                _dbContext.SaveChanges();

                foreach (var cartItem in cart.CartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.OrderId,
                        ProductId = cartItem.ProductId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.Product.Price
                    };

                    _dbContext.OrderItems.Add(orderItem);
                }

                // Clear the user's cart
                _dbContext.CartItems.RemoveRange(cart.CartItems);
                _dbContext.Carts.Remove(cart);
                _dbContext.SaveChanges();

                // Display the order placed successfully message
                ViewData["ConfirmationMessage"] = "Order placed successfully!";
                return View();
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }
        public ActionResult ContactUs()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        //Action method to clear the cart
        [HttpPost]
        [Route("ClearCart")]
        public ActionResult ClearCart()
        {
            // Get the user ID of the logged-in user
            var user = _userManager.GetUserAsync(User).Result;

            // Retrieve the user's cart
            var cart = _dbContext.Carts
                .Include(c => c.CartItems)
                .FirstOrDefault(c => c.UserId == user.Id);

            if (cart != null)
            {
                // Update product quantities in stock
                foreach (var cartItem in cart.CartItems)
                {
                    var product = _dbContext.Products.FirstOrDefault(p => p.ProductId == cartItem.ProductId);
                    if (product != null)
                    {
                        product.QuantityInStock += cartItem.Quantity;
                    }
                }

                // Clear the cart and save changes
                _dbContext.CartItems.RemoveRange(cart.CartItems);
                _dbContext.SaveChanges();

                // Redirect to the ViewCart action
                return RedirectToAction("ViewCart");
            }
            else
            {
                ViewBag.ErrorMessage = "Cart not found for the user";
                // Redirect to the ViewCart action with an error message
                return RedirectToAction("ViewCart");
            }
        }

    }
}

