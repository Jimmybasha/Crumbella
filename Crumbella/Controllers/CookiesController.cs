using Crumbella.Data.Services;
using Crumbella.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;

namespace Crumbella.Controllers
{
    public class CookiesController : Controller
    {
        private readonly ICookieService cookieService;
        private readonly IWebHostEnvironment webHostEnvironment;

        public CookiesController(ICookieService cookieService, IWebHostEnvironment webHostEnvironment)
        {
            this.cookieService = cookieService;
            this.webHostEnvironment = webHostEnvironment;
        }

        // GET: Cookies
        public async Task<IActionResult> Index()
        {
            var data = await cookieService.getAllCookies();
            return View(data);
        }

        // GET: Cookies/Privacy
        public IActionResult Privacy() => View();

        // GET: Cookies/CreateCookie
        [Authorize(Roles = "Admin")]
        public IActionResult CreateCookie() => View();

        // POST: Cookies/CreateCookie
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCookie(Cookie cookie)
        {
            if (cookie.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "Image is required.");
            }

            if (ModelState.IsValid)
            {
                // Save uploaded image
                var wwwRootPath = webHostEnvironment.WebRootPath;
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(cookie.ImageFile.FileName);
                var folderPath = Path.Combine(wwwRootPath, "images", "cookies");

                Directory.CreateDirectory(folderPath); // Safe — creates only if not exists

                var fullPath = Path.Combine(folderPath, fileName);

                using (var fileStream = new FileStream(fullPath, FileMode.Create))
                {
                    await cookie.ImageFile.CopyToAsync(fileStream);
                }

                cookie.ImageURL = "/images/cookies/" + fileName;

                await cookieService.addCookie(cookie);
                TempData["Created"] = true;

                return RedirectToAction(nameof(Index));
            }

            return View(cookie);
        }

        // GET: Cookies/Details/1
        public async Task<IActionResult> CookieDetails(int id)
        {
            var cookie = await cookieService.getCookieById(id);
            return cookie == null ? View("NotFound") : View(cookie);
        }

        // GET: Cookies/EditCookie/2
        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> EditCookie(int id)
        {
            var cookie = await cookieService.getCookieById(id);
            return cookie == null ? View("NotFound") : View(cookie);
        }

        // POST: Cookies/EditCookie/2
        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> EditCookie(int id, Cookie cookie)
        {
            if (ModelState.IsValid)
            {
                var existingCookie = await cookieService.getCookieById(id);
                if (existingCookie == null) return View("NotFound");
                // Manually update properties
                existingCookie.Name = cookie.Name;
                existingCookie.Description = cookie.Description;
                existingCookie.Quantity = cookie.Quantity;
                existingCookie.Price = cookie.Price;

                if (cookie.ImageFile != null)
                {
                    var wwwRootPath = webHostEnvironment.WebRootPath;
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(cookie.ImageFile.FileName);
                    var folderPath = Path.Combine(wwwRootPath, "images", "cookies");

                    Directory.CreateDirectory(folderPath);
                    var fullPath = Path.Combine(folderPath, fileName);

                    using (var fileStream = new FileStream(fullPath, FileMode.Create))
                    {
                        await cookie.ImageFile.CopyToAsync(fileStream);
                    }

                    existingCookie.ImageURL = "/images/cookies/" + fileName;
                }
                await cookieService.updateCookie(id, existingCookie);
                TempData["Edited"] = true;
                return RedirectToAction(nameof(Index));
            }

            return View(cookie);
        }

        // GET: Cookies/DeleteCookie/2
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> DeleteCookie(int id)
        {
            var cookie = await cookieService.getCookieById(id);
            return cookie == null ? View("NotFound") : View(cookie);
        }

        // POST: Cookies/DeleteCookie/2
        [HttpPost, ActionName("DeleteCookie")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> DeleteCookieConfirmed(int id)
        {
            var cookie = await cookieService.getCookieById(id);
            if (cookie == null) return View("N");

            await cookieService.deleteCookie(id);
            TempData["Deleted"] = true;
            return RedirectToAction(nameof(Index));
        }
    }
}
