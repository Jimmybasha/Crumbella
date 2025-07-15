using Crumbella.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Crumbella.Data.ShoppingCart
{
    public class ShoppingCart
    {

        public AppDbContext context { get; set; }

        public string ShoppingCartId { get; set; }

        public List<ShoppingCartItem>  shoppingCartItems { get; set; }

        public ShoppingCart(AppDbContext context)
        {
            this.context = context;
        }


        public static ShoppingCart GetShoppingCart(IServiceProvider services)
{
    var httpContextAccessor = services.GetRequiredService<IHttpContextAccessor>();
    var httpContext = httpContextAccessor.HttpContext;

    if (httpContext == null)
    {
        throw new InvalidOperationException("Cannot access ShoppingCart outside an HTTP request.");
    }

    var session = httpContext.Session;
    var context = services.GetRequiredService<AppDbContext>();

    string cartId = session.GetString("CartId") ?? Guid.NewGuid().ToString();
    session.SetString("CartId", cartId);

    return new ShoppingCart(context)
    {
        ShoppingCartId = cartId
    };
}



   

        public List<ShoppingCartItem> GetShoppingCartItems()
        {
            return shoppingCartItems ?? (shoppingCartItems = context.ShoppingCartItems
                .Where(item => item.ShoppingCartId == ShoppingCartId)
                .Include(c => c.Cookie)
                .ToList());
        }
        public double GetShoppingCartTotal()
        {
            var total = context.ShoppingCartItems
                .Where(item => item.ShoppingCartId == ShoppingCartId)
                .Select(item => item.Cookie.Price * item.Amount)
                .Sum();
            return total;
        }

        public void AddItemToCart(Cookie cookie)
        {
            var shoppingCartItem = context.ShoppingCartItems
                .FirstOrDefault(item => item.Cookie.Id == cookie.Id && item.ShoppingCartId == ShoppingCartId);
            if (shoppingCartItem == null)
            {
                shoppingCartItem = new ShoppingCartItem
                {
                    ShoppingCartId = ShoppingCartId,
                    Cookie = cookie,
                    Amount = 1
                };
                context.ShoppingCartItems.Add(shoppingCartItem);
            }
            else
            {
                shoppingCartItem.Amount++;
            }
            context.SaveChanges();

        }

        public void RemoveItemFromCart(Cookie cookie)
        {
            var shoppingCartItem = context.ShoppingCartItems
                .FirstOrDefault(item => item.Cookie.Id == cookie.Id && item.ShoppingCartId == ShoppingCartId);
            if (shoppingCartItem != null)
            {
                if (shoppingCartItem.Amount > 1)
                {
                    shoppingCartItem.Amount--;
                }
                else
                {
                    context.ShoppingCartItems.Remove(shoppingCartItem);
                }
                context.SaveChanges();
            }
        }

        public async Task RemoveAllFromCart(Cookie cookie)
        {

            var itemsToRemove = await context.ShoppingCartItems
                ?.Where(s => s.Cookie.Id == cookie.Id && s.ShoppingCartId == ShoppingCartId)
                ?.ToListAsync();

            if (itemsToRemove != null && itemsToRemove.Any())
            {
                 context.ShoppingCartItems.RemoveRange(itemsToRemove);
                await context.SaveChangesAsync();
            }
        }
        public async Task ClearShoppingCartAsync()
        {

            var itemsToRemove = await context.ShoppingCartItems
                ?.Where(s => s.ShoppingCartId == ShoppingCartId)
                ?.ToListAsync();

            if (itemsToRemove != null && itemsToRemove.Any())
            {
                context.ShoppingCartItems.RemoveRange(itemsToRemove);
                await context.SaveChangesAsync();
            }
        }

    }
}
