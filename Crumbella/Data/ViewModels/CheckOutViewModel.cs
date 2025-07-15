using System.ComponentModel.DataAnnotations;

public class CheckoutViewModel
{
    [Required]
    public string UserName { get; set; }

    [Required, EmailAddress]
    public string UserEmailAddress { get; set; }

    [Required, Phone]
    public string UserPhone { get; set; }

    [Required]
    public string Address { get; set; }
}
