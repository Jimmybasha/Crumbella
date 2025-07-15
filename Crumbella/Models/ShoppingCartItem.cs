using System.ComponentModel.DataAnnotations;

namespace Crumbella.Models
{
    public class ShoppingCartItem
    {
        [Key]
        public int Id { get; set; }

        public Cookie Cookie { get; set; }

        public int Amount { get; set; }

        public string ShoppingCartId { get; set; }




    }
}
