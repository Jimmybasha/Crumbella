using Crumbella.Models;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

public class EmailService : IEmailService
{
    private const string TokenEndpoint = "https://oauth2.googleapis.com/token";
    private const string SendEndpoint = "https://gmail.googleapis.com/gmail/v1/users/me/messages/send";

    private static readonly HttpClient HttpClient = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    private static string? cachedAccessToken;
    private static DateTime cachedAccessTokenExpiresUtc = DateTime.MinValue;
    private static readonly SemaphoreSlim tokenLock = new SemaphoreSlim(1, 1);

    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendOrderConfirmationEmailAsync(Order order)
    {
        // Order confirmations are sent with the Gmail API over HTTPS: Google's
        // servers deliver the message, so it carries Google's own SPF and DKIM
        // and reaches the inbox. SMTP is not used because the free hosting plan
        // blocks the SMTP ports, so an SMTP send never leaves the container.
        var clientId = _config["Gmail:ClientId"];
        var clientSecret = _config["Gmail:ClientSecret"];
        var refreshToken = _config["Gmail:RefreshToken"];
        var senderEmail = _config["Gmail:SenderEmail"] ?? _config["Gmail:Email"];
        var senderName = _config["Gmail:SenderName"] ?? "Crumbella";

        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret)
            || string.IsNullOrWhiteSpace(refreshToken) || string.IsNullOrWhiteSpace(senderEmail))
        {
            Console.WriteLine("EMAIL ERROR: Gmail API is not configured (Gmail:ClientId / Gmail:ClientSecret / Gmail:RefreshToken / Gmail:SenderEmail).");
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

        var text = $@"Hi {order.UserName},

Thank you for your order!

Delivering To:
{order.Address}

Your order is expected to arrive within 1 - 2 days.

Date: {order.OrderDateLocal:G}

Your order:
{string.Join("\n", order.OrderItems.Select(item => $"- {item.Cookie?.Name ?? "Cookie"} x {item.Amount}"))}

Delivery Fee: 25 EGP
Total Price: {total} EGP

Enjoy your cookies!
Best regards,
Crumbella Team";

        try
        {
            var accessToken = await GetAccessTokenAsync(clientId, clientSecret, refreshToken);

            if (string.IsNullOrWhiteSpace(accessToken))
            {
                return;
            }

            var raw = BuildRawMessage(senderEmail, senderName, order.Email, order.UserName, "Thank you for your Crumbella Order!", text, html);

            using var request = new HttpRequestMessage(HttpMethod.Post, SendEndpoint)
            {
                Content = JsonContent.Create(new { raw })
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            request.Headers.Add("accept", "application/json");

            Console.WriteLine($"Sending order confirmation to {order.Email}");

            using var response = await HttpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("EMAIL SUCCESS: Confirmation sent.");
                return;
            }

            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"EMAIL ERROR: Gmail API returned {(int)response.StatusCode} {response.ReasonPhrase}.");
            Console.WriteLine($"EMAIL ERROR BODY: {body}");
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("EMAIL ERROR: Gmail API request timed out after 15 seconds.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"EMAIL ERROR: {ex}");
        }
    }

    private static async Task<string?> GetAccessTokenAsync(string clientId, string clientSecret, string refreshToken)
    {
        if (!string.IsNullOrWhiteSpace(cachedAccessToken) && DateTime.UtcNow < cachedAccessTokenExpiresUtc)
        {
            return cachedAccessToken;
        }

        await tokenLock.WaitAsync();

        try
        {
            if (!string.IsNullOrWhiteSpace(cachedAccessToken) && DateTime.UtcNow < cachedAccessTokenExpiresUtc)
            {
                return cachedAccessToken;
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, TokenEndpoint)
            {
                Content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["client_id"] = clientId,
                    ["client_secret"] = clientSecret,
                    ["refresh_token"] = refreshToken,
                    ["grant_type"] = "refresh_token"
                })
            };

            using var response = await HttpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"EMAIL ERROR: Google refused the refresh token ({(int)response.StatusCode} {response.ReasonPhrase}).");
                Console.WriteLine($"EMAIL ERROR BODY: {body}");
                return null;
            }

            var payload = await response.Content.ReadFromJsonAsync<AccessTokenResponse>();

            if (payload == null || string.IsNullOrWhiteSpace(payload.access_token))
            {
                Console.WriteLine("EMAIL ERROR: Google returned no access token.");
                return null;
            }

            cachedAccessToken = payload.access_token;
            cachedAccessTokenExpiresUtc = DateTime.UtcNow.AddSeconds(Math.Max(60, payload.expires_in - 60));

            return cachedAccessToken;
        }
        finally
        {
            tokenLock.Release();
        }
    }

    private static string BuildRawMessage(string senderEmail, string senderName, string toEmail, string? toName, string subject, string text, string html)
    {
        var boundary = "crumbella-" + Guid.NewGuid().ToString("N");

        var message = new StringBuilder();
        message.Append($"From: {EncodeHeader(senderName)} <{senderEmail}>\r\n");
        message.Append(string.IsNullOrWhiteSpace(toName)
            ? $"To: {toEmail}\r\n"
            : $"To: {EncodeHeader(toName!)} <{toEmail}>\r\n");
        message.Append($"Subject: {EncodeHeader(subject)}\r\n");
        message.Append("MIME-Version: 1.0\r\n");
        message.Append($"Content-Type: multipart/alternative; boundary=\"{boundary}\"\r\n\r\n");
        message.Append($"--{boundary}\r\n");
        message.Append("Content-Type: text/plain; charset=UTF-8\r\n");
        message.Append("Content-Transfer-Encoding: base64\r\n\r\n");
        message.Append(ToBase64Block(text));
        message.Append($"\r\n--{boundary}\r\n");
        message.Append("Content-Type: text/html; charset=UTF-8\r\n");
        message.Append("Content-Transfer-Encoding: base64\r\n\r\n");
        message.Append(ToBase64Block(html));
        message.Append($"\r\n--{boundary}--\r\n");

        var bytes = Encoding.UTF8.GetBytes(message.ToString());

        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .Replace("=", "");
    }

    private static string EncodeHeader(string value)
    {
        if (value.All(c => c < 128))
        {
            return value;
        }

        return $"=?UTF-8?B?{Convert.ToBase64String(Encoding.UTF8.GetBytes(value))}?=";
    }

    private static string ToBase64Block(string value)
    {
        var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
        var builder = new StringBuilder();

        for (var i = 0; i < encoded.Length; i += 76)
        {
            builder.Append(encoded.Substring(i, Math.Min(76, encoded.Length - i)));
            builder.Append("\r\n");
        }

        return builder.ToString();
    }

    private sealed class AccessTokenResponse
    {
        public string? access_token { get; set; }
        public int expires_in { get; set; }
    }
}
