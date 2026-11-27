using Crumbella.Data.Services;
using Crumbella.Data.ShoppingCart;
using Crumbella.Data.ViewModels;
using Crumbella.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Crumbella.Controllers
{
    public class OrdersController : Controller
    {

        private readonly ICookieService cookieService;
        private readonly ShoppingCart shoppingCart;
        private readonly IOrderService orderService;
        private readonly UserManager<ApplicationUser> userManager;


        public OrdersController(ICookieService cookieService, ShoppingCart shoppingCart, IOrderService orderService, UserManager<ApplicationUser> userManager)
        {
            this.cookieService = cookieService;
            this.shoppingCart = shoppingCart;
            this.orderService = orderService;
            this.userManager = userManager;
        }


        public async Task<IActionResult> Index()
        {
            // This action can be used to display a list of orders 
            string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            string userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var orders = await orderService.GetOrdersByUserIdAsync(userId, userRole);
            return View(orders);
        }

        public IActionResult ShoppingCart()
        {
            var items = shoppingCart.GetShoppingCartItems();

            var response = new ShoppingCartViewModel()
            {
                ShoppingCart = shoppingCart,
                ShoppingCartTotal = shoppingCart.GetShoppingCartTotal()
            };

            return View(response);

        }

        [HttpPost]
        public async Task<IActionResult> AddToShoppingCart(int id)
        {
            var cookie = await cookieService.getCookieById(id);
            if (cookie == null)
            {
                return NotFound();
            }
            // Add the cookie to the shopping cart
            if (cookie != null)
            {
                shoppingCart.AddItemToCart(cookie);
            }
            var quantity = shoppingCart.GetShoppingCartItems().Sum(i => i.Amount);
            return Ok(new { quantity });
        }


        [HttpPost]
        public async Task<IActionResult> IncreaseShoppingCart(int id)
        {
            var cookie = await cookieService.getCookieById(id);
            if (cookie == null) return NotFound();

            var currentItem = shoppingCart.GetShoppingCartItems().FirstOrDefault(i => i.Cookie.Id == id);

            if (currentItem != null && currentItem.Amount >= cookie.Quantity)
            {
                return Json(new
                {
                    itemAmount = currentItem.Amount,
                    total = shoppingCart.GetShoppingCartTotal(),
                    cartCount = shoppingCart.GetShoppingCartItems().Sum(i => i.Amount),
                    maxReached = true
                });
            }

            shoppingCart.AddItemToCart(cookie);
            var updatedCartItems = shoppingCart.GetShoppingCartItems();
            var itemAmount = updatedCartItems.FirstOrDefault(i => i.Cookie.Id == id)?.Amount ?? 0;

            return Json(new
            {
                itemAmount,
                total = shoppingCart.GetShoppingCartTotal(),
                cartCount = updatedCartItems.Sum(i => i.Amount),
                maxReached = false
            });
        }


        [HttpPost]
        public IActionResult RemoveItemFromShoppingCart(int id)
        {
            var cookie = cookieService.getCookieById(id).Result;
            if (cookie == null) return NotFound();

            shoppingCart.RemoveItemFromCart(cookie);

            var cartItems = shoppingCart.GetShoppingCartItems();
            var total = shoppingCart.GetShoppingCartTotal();
            Console.WriteLine(shoppingCart.GetShoppingCartTotal());
            var itemAmount = cartItems.FirstOrDefault(i => i.Cookie.Id == id)?.Amount ?? 0;
            var cartCount = cartItems.Sum(i => i.Amount);

            // ✅ FIX: Make sure you're returning total
            return Ok(new { itemAmount, total, cartCount });
        }
        [HttpPost]
        public async Task<IActionResult> RemoveAllFromShoppingCart(int id)
        {
            try
            {
                var cookie = await cookieService.getCookieById(id);
                if (cookie == null)
                {
                    return NotFound(new { message = "Cookie not found" });
                }

                await shoppingCart.RemoveAllFromCart(cookie);

                var updatedCartItems = shoppingCart.GetShoppingCartItems();
                var total = shoppingCart.GetShoppingCartTotal();

                int cartCount = updatedCartItems.Sum(i => i.Amount);

                return Json(new
                {
                    itemAmount = 0,
                    total,
                    cartCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Server error", details = ex.Message });
            }
        }


        [HttpGet]
        public IActionResult Checkout()
        {
            var model = new CheckoutViewModel();
            var items = shoppingCart.GetShoppingCartItems();

            if (items == null || !items.Any())
            {
                // Redirect to cookies page if the cart is empty
                return RedirectToAction("Index", "Cookies");
            }

            if (User.Identity.IsAuthenticated)
            {
                var user = userManager.GetUserAsync(User).Result;

                // Pre-fill info if user is signed in
                model.UserEmailAddress = user.Email;
                model.UserName = user.FullName;
                model.UserPhone = user.PhoneNumber;
                model.Address = user.Address; 
                // You can retrieve more data from your Identity DB if needed
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var items = shoppingCart.GetShoppingCartItems();



            if (items.Count == 0)
            {
                return RedirectToAction("Index", "Cookies");
            }

            if (!ModelState.IsValid)
            {
                return View(model); // Re-display the form with validation errors
            }
            string userId = User.Identity.IsAuthenticated ? User.FindFirst(ClaimTypes.NameIdentifier)?.Value : "Anonymous";


            await orderService.StoreOrderAsync(
        items,
        userId,
        model.UserEmailAddress,
        model.UserName,
        model.UserPhone,
        model.Address
    );
           Console.WriteLine("CHECKOUT: Starting cart clear");

await shoppingCart.ClearShoppingCartAsync();

Console.WriteLine("CHECKOUT: Cart cleared");

Console.WriteLine("CHECKOUT: Returning OrderCompleted");

return View("OrderCompleted");
        }


    }
}
