using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Crumbella.Models
{
    public class ApplicationUser:IdentityUser
    {


        [Display(Name = "Full Name")]
        public string FullName { get; set; }
        [Required]
        public string Address { get; set; }

    }
}
