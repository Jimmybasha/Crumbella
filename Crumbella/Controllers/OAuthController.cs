using Microsoft.AspNetCore.Mvc;

namespace Crumbella.Controllers
{
    // Temporary: used once, to receive the authorization code from Google while
    // the Gmail refresh token is being set up. Removed once the token is stored.
    public class OAuthController : Controller
    {
        [HttpGet]
        public IActionResult Callback(string? code, string? error)
        {
            return Content($"code={code}\nerror={error}", "text/plain");
        }
    }
}
