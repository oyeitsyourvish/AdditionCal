using Microsoft.AspNetCore.Mvc;

namespace AdditionProgram.Controllers
{
    public class AdditionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
