using Crumbella.Models;

public interface IEmailService
{
    Task SendOrderConfirmationEmailAsync(Order order);
}
