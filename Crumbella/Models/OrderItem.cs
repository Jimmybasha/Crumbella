using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crumbella.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }


        public int Amount { get; set; }

        public double Price { get; set; }

        public int CookieId { get; set; }

        [ForeignKey("CookieId")]
        public virtual Cookie  Cookie { get; set; }

        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public Order Order { get; set; }


    }
}
