using Crumbella.Data;
using Crumbella.Data.Services;
using Crumbella.Data.ShoppingCart;
using Crumbella.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace Crumbella.DependencyInjection
{
    public static class DependencyInjection
    {
        public static void RegisterProjectServices(this IServiceCollection services)
        {
            // Register your services here
            // Add other services as needed

             services.AddScoped<ICookieService, CookieService>();
             services.AddScoped<IEmailService, EmailService>();
             services.AddScoped<IOrderService, OrderService>();
            services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<AppDbContext>();
            services.AddMemoryCache();
            services.AddAuthentication(opt =>
            {
                opt.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            });

            // ✅ Add IHttpContextAccessor (needed for session access)
            
            services.AddHttpContextAccessor();

            services.AddScoped(sc => ShoppingCart.GetShoppingCart(sc));


        }
    }
}
