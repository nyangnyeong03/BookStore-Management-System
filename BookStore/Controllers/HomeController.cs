using Microsoft.AspNetCore.Mvc;

namespace YourProject.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Books()
        {
            return View();
        }

        // ✅ ADD THIS
        public IActionResult Cart()
        {
            return View();
        }

        public IActionResult AdminLogin()
        {
            return View();
        }
    }
}