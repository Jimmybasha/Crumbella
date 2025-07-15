using Crumbella.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Crumbella.Data.Services
{
    public class CookieService : ICookieService
    {


        private readonly AppDbContext context;

        public CookieService(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Cookie>> getAllCookies()
        {

            var cookies = await context.Cookies.ToListAsync();
            return cookies;

        }
        public async Task<Cookie>? getCookieById(int id)
        {
            var cookie = await context.Cookies.FirstOrDefaultAsync(c => c.Id == id);
            return cookie;
        }
        public async Task addCookie(Cookie cookie)
        {

         await context.Cookies.AddAsync(cookie);
         await context.SaveChangesAsync();

        }

       
      
        public async Task<Cookie> updateCookie(int id, Cookie newCookie)
        {

            context.Update(newCookie);
            await context.SaveChangesAsync();
            return newCookie;

        }


        public async Task deleteCookie(int id)
        {
            var cookie = await context.Cookies.FirstOrDefaultAsync(c => c.Id == id);
            if (cookie != null)
            {
                context.Cookies.Remove(cookie);
               await context.SaveChangesAsync();
            }
        }
    }
}
