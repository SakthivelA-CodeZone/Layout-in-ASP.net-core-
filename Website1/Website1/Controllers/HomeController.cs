using Microsoft.AspNetCore.Mvc;

namespace Website1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Website1.Models.Class1> user = new List<Website1.Models.Class1>()
            {

            new Website1.Models.Class1() { Name = "Harish", Age = "20", Id = 101 },
            new Website1.Models.Class1() { Name = "Grish", Age = "20", Id = 101 },
            new Website1.Models.Class1() { Name = "Yugi", Age = "20", Id = 101 },
            new Website1.Models.Class1() { Name = "Ram", Age = "20", Id = 101 },
            new Website1.Models.Class1() { Name = "Yogesh", Age = "20", Id = 101 },
           };
            
            ViewData["Company name"] = "TCS";
            ViewData["List items"] = user;
            return View();
        }


        public IActionResult about()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
    }
}
