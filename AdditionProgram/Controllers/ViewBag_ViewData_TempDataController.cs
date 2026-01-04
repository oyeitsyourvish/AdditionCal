using Microsoft.AspNetCore.Mvc;

namespace AdditionProgram.Controllers
{
    public class ViewBag_ViewData_TempDataController : Controller
    {
        public IActionResult Index()
        {
            // ViewBag and ViewData has only accissible in same scope(ctrl) but we can access TempData in another Ctrl.
            ViewBag.a = 20;  // this is the updated version of viewdata. and this is declare in object And Also it is Safe And Secure so
            ViewData["b"] = 30; // now its outdated and this is declare in dectionary format
            TempData["c"] = 40; //this is declare in dectionary format
            //return View();  // it return same view of same controller
            return RedirectToAction("Home", "Guest"); // only TempData will show and it redirect another controllere Home is a view and Guest is Ctrl.

        }
    }
}
