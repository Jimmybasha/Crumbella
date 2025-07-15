using System.ComponentModel.DataAnnotations;

namespace Crumbella.Data.ViewModels
{
    public class SignUpViewModel
    {
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }


        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }


        [Display(Name = "Confirm Password")]
        [Required(ErrorMessage = "Confirm Password is required.")]
        [DataType(DataType.Password)]
        [Compare("Password",ErrorMessage ="Passwords do not match")]
        public string ConfirmPassword { get; set; }



        [Display(Name ="Full Name")]
        [Required(ErrorMessage = "Full Name is required.")]
        public string FullName { get; set; }


        [Display(Name = "Phone Number")]
        [Required(ErrorMessage = "Phone Number is required.")]
        [DataType(DataType.PhoneNumber)]
        public string PhoneNumber { get; set; }

        [Display(Name = "Address")]
        [Required(ErrorMessage = "Address is required.")]
        [DataType(DataType.MultilineText)]
        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
        public string  Address { get; set; }


    }
}
