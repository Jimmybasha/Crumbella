using System.ComponentModel.DataAnnotations;

namespace Crumbella.Models
{
    public class Order
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string UserId { get; set; }
        
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Address { get; set; }
        
        [Phone]
        public string PhoneNumber { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public List<OrderItem> OrderItems { get; set; }

    }
}
