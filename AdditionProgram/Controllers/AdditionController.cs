using Microsoft.AspNetCore.Mvc;

namespace AdditionProgram.Controllers
{
    public class AdditionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(IFormCollection obj)
        {
            /*only we show view and using controller known view controller without model*/
            int  num1 = Convert.ToInt32(obj["Text1"].ToString());
            int  num2 = Convert.ToInt32(obj["Text2"].ToString());
            int num3 = num1 + num2;
            ViewBag.Data ="This is the addition result :- "+ num3;
            return View();

        }
    }
}
