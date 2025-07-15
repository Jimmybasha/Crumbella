using Crumbella.Models;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendOrderConfirmationEmailAsync(Order order)
    {
        // Ensure OrderItems and their Cookies are loaded before calling this function
        // Example: Include(o => o.OrderItems).ThenInclude(oi => oi.Cookie)
        Console.WriteLine("Email To: " + order.Email);
        Console.WriteLine("Total Items: " + order.OrderItems?.Count);
        Console.WriteLine("Email Body:");
        Console.WriteLine($@"
    <h2>Hi {order.UserName},</h2>
    ...
    {string.Join("", order.OrderItems.Select(i => $"<li>{i.Cookie?.Name} × {i.Amount}</li>"))}
");

        var smtpClient = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            Credentials = new NetworkCredential(
                _config["Gmail:Email"],        // ✅ Edit in appsettings.json → Gmail:Email
                _config["Gmail:AppPassword"]   // ✅ Edit in appsettings.json → Gmail:AppPassword
            ),
            EnableSsl = true
        };

        var message = new MailMessage
        {
            From = new MailAddress(_config["Gmail:Email"]),  // ✅ Same Gmail as above
            Subject = "🍪 Thank you for your Crumbella Order!",
            Body = $@"
                <h2>Hi {order.UserName},</h2>
                <p>Thank you for your order!</p>
                <p><strong>Delivering To<strong></p>
                <p>{order.Address}</p>
                <p><strong>Your order is expected to arrive within 1 - 2 days.</strong></p>
                <strong>Date:</strong> {order.OrderDate:G}</p>
                <strong><p>Here’s what you ordered:</p></strong>
                <ul>
                    {string.Join("", order.OrderItems.Select(i => $"<li>{i.Cookie.Name} × {i.Amount}</li>"))}
                </ul>
                <p><strong>Delivery Fee:</strong>25 EGP</p>
                <p><strong>Total Price:</strong> {order.OrderItems.Sum(item=>item.Price*item.Amount)+25}</p>
                <p>We’ll contact you if there’s any issue. Enjoy your cookies! 🍪</p>
                <p>Best regards,<br/>Crumbella Team</p>
            ",
            IsBodyHtml = true
        };

        message.To.Add(order.Email);  // ✅ Order email should be collected from anonymous or signed user

        try
        {
            await smtpClient.SendMailAsync(message);
        }
        catch (SmtpException smtpEx)
        {
            Console.WriteLine("SMTP ERROR: " + smtpEx.Message);
            Console.WriteLine("STATUS CODE: " + smtpEx.StatusCode);
            Console.WriteLine("STACK TRACE:\n" + smtpEx.StackTrace);
        }
        catch (Exception ex)
        {
            // ✅ Optional: Log the error properly in a real app
            Console.WriteLine($"Failed to send email: {ex.Message}");
            Console.WriteLine("❌ Email sending failed:");
            Console.WriteLine(ex.Message);
            Console.WriteLine(ex.StackTrace);
        }
    }
}
