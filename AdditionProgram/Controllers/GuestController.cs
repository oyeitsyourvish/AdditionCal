using Microsoft.AspNetCore.Mvc;

namespace AdditionProgram.Controllers
{
    public class GuestController : Controller
    {
        public IActionResult Home()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Services()
        {
            return View();
        }
        public IActionResult Career()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
    }
}
