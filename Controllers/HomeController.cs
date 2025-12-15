using System.Diagnostics;
using Lab10_11_12.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab10_11_12.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            SetSession("id", Guid.NewGuid().ToString());

            if (User.Identity.IsAuthenticated)
            {
                SetCookies("username", User.Identity.Name);
                SetSession("username", User.Identity.Name);
            }
            else
            {
                SetCookies("username", "guest");
                SetSession("username","guest");
            }
            SetCookies("browsername", Request.Headers["User=Agent"].ToString());
                return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult SetCookies(string cookieName, string cookieValue)
        {
           CookieOptions options = new CookieOptions
           {
               Expires = DateTime.Now.AddDays(15),
               HttpOnly = true,
               Secure = true,
               SameSite = SameSiteMode.Strict
           };
            Response.Cookies.Append(cookieName, cookieValue, options);
            return Ok("Cookie has been set successfully.");
        }
        public IActionResult SetSession(string key, string value)
        {
            HttpContext.Session.SetString(key, value);
            return RedirectToAction("Index");
        }
    }
}
