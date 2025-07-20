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
            TimeZoneInfo egyptZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            DateTime egyptTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptZone);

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

            // ⬇️ Reduce quantity from inventory
            foreach (var item in shoppingCartItems)
            {
                var cookie = await context.Cookies.FindAsync(item.Cookie.Id);
                if (cookie != null)
                {
                    cookie.Quantity -= item.Amount;

                    // Optional: prevent negative quantity
                    if (cookie.Quantity < 0)
                        cookie.Quantity = 0;
                }
            }
            await context.SaveChangesAsync();

            // Load related data before sending email
            await context.Entry(order)
                .Collection(o => o.OrderItems)
                .Query()
                .Include(oi => oi.Cookie)
                .LoadAsync();

            await emailService.SendOrderConfirmationEmailAsync(order);

        }
    }
}
