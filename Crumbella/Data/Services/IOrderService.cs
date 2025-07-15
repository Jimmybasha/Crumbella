using Crumbella.Models;

namespace Crumbella.Data.Services
{
    public interface IOrderService
    {

        Task StoreOrderAsync(
            List<ShoppingCartItem> shoppingCartItems,
            string userId,
            string userEmail,
            string userName,
            string userPhone,
            string userAddress
            );

        Task<List<Order>> GetOrdersByUserIdAsync(string userId,string userRole);
    }
}
