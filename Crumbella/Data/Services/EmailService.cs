using Crumbella.Models;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Json;

public class EmailService : IEmailService
{
    private const string BrevoEndpoint = "https://api.brevo.com/v3/smtp/email";

    private static readonly HttpClient HttpClient = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendOrderConfirmationEmailAsync(Order order)
    {
        // Order confirmations go out over HTTPS through Brevo's transactional
        // email API. The hosting platform (Render, free plan) blocks the SMTP
        // ports 25, 465 and 587, so an SMTP send can never leave the container.
        var apiKey = _config["Brevo:ApiKey"];
        var senderEmail = _config["Brevo:SenderEmail"] ?? _config["Gmail:Email"];
        var senderName = _config["Brevo:SenderName"] ?? "Crumbella";

        if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(senderEmail))
        {
            Console.WriteLine("EMAIL ERROR: Brevo is not configured (Brevo:ApiKey / Brevo:SenderEmail).");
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

        var html = $@"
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
                <p>Best regards,<br/>Crumbella Team</p>";

        var payload = new
        {
            sender = new { name = senderName, email = senderEmail },
            to = new[] { new { email = order.Email, name = order.UserName } },
            subject = "Thank you for your Crumbella Order!",
            htmlContent = html
        };

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, BrevoEndpoint)
            {
                Content = JsonContent.Create(payload)
            };
            request.Headers.Add("api-key", apiKey);
            request.Headers.Add("accept", "application/json");

            Console.WriteLine($"Sending order confirmation to {order.Email}");

            using var response = await HttpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("EMAIL SUCCESS: Confirmation sent.");
                return;
            }

            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"EMAIL ERROR: Brevo returned {(int)response.StatusCode} {response.ReasonPhrase}.");
            Console.WriteLine($"EMAIL ERROR BODY: {body}");
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("EMAIL ERROR: Brevo request timed out after 15 seconds.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"EMAIL ERROR: {ex}");
        }
    }
}
