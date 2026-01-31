using Microsoft.AspNetCore.Mvc;
using WebPortal.Models;

namespace WebPortal.Controllers
{
    
    public class HomeController : Controller
    {
        private static List<RegisteredUser> users = new List<RegisteredUser>();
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
        public IActionResult Register(RegisteredUser user)
        {
            users.Add(user);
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
        [HttpGet]
        public IActionResult UsersList()
        {
            ViewBag.Users = users; 
            return View();         
        }



    }
}
