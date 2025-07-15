using Crumbella.Models;

namespace Crumbella.Data.Services
{
    public interface ICookieService
    {

        Task<IEnumerable<Cookie>> getAllCookies();

        Task<Cookie>? getCookieById(int id);

        Task addCookie(Cookie cookie);

        Task<Cookie> updateCookie(int id,Cookie newCookie);

         Task deleteCookie(int id);






    }
}
