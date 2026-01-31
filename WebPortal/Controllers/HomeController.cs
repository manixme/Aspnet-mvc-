using Microsoft.AspNetCore.Mvc;

namespace WebPortal.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(string Name,string Email)
        {
            return Content("Information succesfully Entered");
        }
        [HttpGet]
        public IActionResult Feedback()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Feedback(string Feedback, int Rating)
        {
            return Content("THanks For the Feedback");
        }

    }
}
