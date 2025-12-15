using Microsoft.AspNetCore.Mvc;

namespace Lab10_11_12.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.sessionId = HttpContext.Session.GetString("id");
            ViewBag.sessionUsername = HttpContext.Session.GetString("username");
            return View();
        }
    }
}
