using Microsoft.AspNetCore.Mvc;

namespace Crumbella.Data.ViewComponents
{
    public class ShoppingCartSummaryViewComponent :ViewComponent
    {

        private readonly Crumbella.Data.ShoppingCart.ShoppingCart shoppingCart;
        public ShoppingCartSummaryViewComponent(Crumbella.Data.ShoppingCart.ShoppingCart shoppingCart)
        {
            this.shoppingCart = shoppingCart;
        }
        public IViewComponentResult Invoke()
        {
            var items = shoppingCart.context.ShoppingCartItems
                .Where(i => i.ShoppingCartId == shoppingCart.ShoppingCartId)
                .ToList();
            var totalQuantity = shoppingCart.context.ShoppingCartItems
                .Where(i => i.ShoppingCartId == shoppingCart.ShoppingCartId)
                .Sum(i => i.Amount); 
            return View(totalQuantity);


        }

    }
}
