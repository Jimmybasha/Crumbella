using Crumbella.Models;
using Microsoft.EntityFrameworkCore;

namespace Crumbella.Data.Services
{
    public class OrderService : IOrderService
    {

        private readonly AppDbContext context;
        private readonly IEmailService emailService;

        public OrderService(AppDbContext context,IEmailService emailService)
        {
            this.context = context;
            this.emailService = emailService;

        }

        public async Task<List<Order>> GetOrdersByUserIdAsync(string userId,string userRole)
        {
            var orders = await context.Orders.
                Include(n => n.OrderItems).ThenInclude(oi => oi.Cookie).ToListAsync();

            if (userRole != "Admin")
            {
                orders = orders.Where(o => o.UserId == userId).ToList();
            }
            return orders;
        }

       
public async Task StoreOrderAsync(
    List<ShoppingCartItem> shoppingCartItems,
    string userId,
    string userEmail,
    string userName,
    string userPhone,
    string userAddress)
{
    Console.WriteLine("CHECKOUT: Starting order save");

    TimeZoneInfo egyptZone =
        TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");

    DateTime egyptTime =
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptZone);

    var order = new Order()
    {
        UserId = userId,
        Email = userEmail,
        UserName = userName,
        PhoneNumber = userPhone,
        Address = userAddress,
        OrderDate = egyptTime,
        OrderItems = shoppingCartItems.Select(item => new OrderItem()
        {
            CookieId = item.Cookie.Id,
            Amount = item.Amount,
            Price = item.Cookie.Price
        }).ToList()
    };

    await context.Orders.AddAsync(order);

    foreach (var item in shoppingCartItems)
    {
        var cookie = await context.Cookies.FindAsync(item.Cookie.Id);

        if (cookie != null)
        {
            cookie.Quantity -= item.Amount;

            if (cookie.Quantity < 0)
                cookie.Quantity = 0;
        }
    }

    await context.SaveChangesAsync();

    Console.WriteLine("CHECKOUT: Order saved successfully");

    await context.Entry(order)
        .Collection(o => o.OrderItems)
        .Query()
        .Include(oi => oi.Cookie)
        .LoadAsync();

    Console.WriteLine("CHECKOUT: Order items loaded");

    Console.WriteLine("CHECKOUT: Starting Gmail");

    await emailService.SendOrderConfirmationEmailAsync(order);

    Console.WriteLine("CHECKOUT: Gmail method returned");
}

    }
}
