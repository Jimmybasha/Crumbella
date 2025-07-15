using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crumbella.Models
{
    public class Cookie
    {

        [Key]
        public int Id { get; set; }
        public string? ImageURL { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be non-negative.")]
        
        public double Price { get; set; }

        [Required(ErrorMessage = "Name is required.")]

        public string Name { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }



    }
}
