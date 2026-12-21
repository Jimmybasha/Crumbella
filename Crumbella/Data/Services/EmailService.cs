
using Crumbella.Models;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendOrderConfirmationEmailAsync(Order order)
    {
        var gmailEmail = _config["Gmail:Email"];
        var gmailPassword = _config["Gmail:AppPassword"];

        if (string.IsNullOrWhiteSpace(gmailEmail) ||
            string.IsNullOrWhiteSpace(gmailPassword))
        {
            Console.WriteLine("EMAIL ERROR: Gmail configuration is missing.");
            return;
        }

        if (string.IsNullOrWhiteSpace(order.Email))
        {
            Console.WriteLine("EMAIL ERROR: Customer email is missing.");
            return;
        }

        if (order.OrderItems == null || !order.OrderItems.Any())
        {
            Console.WriteLine("EMAIL ERROR: Order items are missing.");
            return;
        }

        var itemsHtml = string.Join(
            "",
            order.OrderItems.Select(item =>
                $"<li>{WebUtility.HtmlEncode(item.Cookie?.Name ?? "Cookie")} × {item.Amount}</li>")
        );

        var total = order.OrderItems.Sum(item => item.Price * item.Amount) + 25;

        using var message = new MailMessage
        {
            From = new MailAddress(gmailEmail, "Crumbella"),
            Subject = "Thank you for your Crumbella Order!",
            IsBodyHtml = true,
            Body = $@"
                <h2>Hi {WebUtility.HtmlEncode(order.UserName)},</h2>
                <p>Thank you for your order!</p>
                <p><strong>Delivering To:</strong></p>
                <p>{WebUtility.HtmlEncode(order.Address)}</p>
                <p>Your order is expected to arrive within 1 - 2 days.</p>
                <p><strong>Date:</strong> {order.OrderDateLocal:G}</p>
                <p><strong>Your order:</strong></p>
                <ul>{itemsHtml}</ul>
                <p><strong>Delivery Fee:</strong> 25 EGP</p>
                <p><strong>Total Price:</strong> {total} EGP</p>
                <p>Enjoy your cookies!</p>
                <p>Best regards,<br/>Crumbella Team</p>"
        };

        message.To.Add(order.Email);

        using var smtpClient = new SmtpClient("smtp.gmail.com", 587)
        {
            Credentials = new NetworkCredential(gmailEmail, gmailPassword),
            EnableSsl = true
        };

        try
        {
            using var timeout = new CancellationTokenSource(
                TimeSpan.FromSeconds(15)
            );

            Console.WriteLine($"Sending order confirmation to {order.Email}");

            await smtpClient.SendMailAsync(message,timeout.Token);

            Console.WriteLine("EMAIL SUCCESS: Confirmation sent.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("EMAIL ERROR: Gmail sending timed out after 15 seconds.");
        }
        catch (SmtpException ex)
        {
            Console.WriteLine($"SMTP ERROR: {ex.Message}");
            Console.WriteLine($"SMTP STATUS: {ex.StatusCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"EMAIL ERROR: {ex}");
        }
    }
}
