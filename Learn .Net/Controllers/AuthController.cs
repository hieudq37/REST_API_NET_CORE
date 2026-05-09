using Microsoft.AspNetCore.Mvc;

namespace Learn_.Net.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
    }
}
