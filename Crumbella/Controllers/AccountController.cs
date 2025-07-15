using Crumbella.Data;
using Crumbella.Data.ShoppingCart;
using Crumbella.Data.Static;
using Crumbella.Data.ViewModels;
using Crumbella.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Crumbella.Controllers
{
    public class AccountController : Controller
    {

        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly AppDbContext context;
        private readonly ShoppingCart shoppingCart;



        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            AppDbContext context,
            ShoppingCart shoppingCart
            )
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.context = context;
            this.shoppingCart = shoppingCart;
        }

        public IActionResult Login() => View(new LoginViewModel());


        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid) return View(loginViewModel);

            var user = await userManager.FindByEmailAsync(loginViewModel.EmailAddress);

            if (user != null)
            {
                var passCheck = await userManager.CheckPasswordAsync(user, loginViewModel.Password);

                if (passCheck)
                {
                    var result = await signInManager.PasswordSignInAsync(user, loginViewModel.Password, false, false);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index", "Cookies");
                    }
                }
                TempData[key: "Error"] = "Invalid login attempt. Please check your email and password.";
                return View(loginViewModel);

            }

            TempData[key: "Error"] = "Invalid login attempt. Please check your email and password.";
            return View(loginViewModel);


        }


        public async Task<IActionResult> Logout()
        {
            // Clear the shopping cart when logging out
            await shoppingCart.ClearShoppingCartAsync();
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Cookies");

        }

        public IActionResult Register() => View(new SignUpViewModel());


        [HttpPost]
        public async Task<IActionResult> Register(SignUpViewModel signUpViewModel)
        {
            if (!ModelState.IsValid) return View(signUpViewModel);
            
            var user = await userManager.FindByEmailAsync(signUpViewModel.EmailAddress);

            if (user != null)
            {
                TempData["Error"] = "This email Address is already in use";
                return View(signUpViewModel);
            }

           var newUser = new ApplicationUser
            {
               UserName = signUpViewModel.EmailAddress, // ✅ fix this line
               Email = signUpViewModel.EmailAddress,
                FullName = signUpViewModel.FullName,
                PhoneNumber = signUpViewModel.PhoneNumber,
                Address = signUpViewModel.Address
            };
            var result = await userManager.CreateAsync(newUser, signUpViewModel.Password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(newUser,UserRoles.User);
            return View("RegisterCompleted");
            }
            // Add model errors if creation failed
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(signUpViewModel); // ❌ Previously returned success view even on failure

        }

        [Authorize(Roles = "Admin")]
    
        public async Task<IActionResult> Users()
        {
            var users = await context.Users.ToListAsync();

            return View(users);
        }

    }
}
