using AdditionProgram.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdditionProgram.Controllers
{
    public class SIWIthModelController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(SI obje)
        {
            // in this we used model in parameter.
            ViewBag.Result = "Simple Interest is :- " + (obje.P * obje.R * obje.T) / 100;
            return View();
        }
    }
}
