using First_Dot_Net_Project.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace First_Dot_Net_Project.Controllers
{
    [Route("[controller]/[action]")]
    public class HomeController : Controller
    {
        [Route("")]
        [Route("~/")]
        [Route("~/Home")]
        public IActionResult Index()

        {
            ViewData["VD"] = "ViewData";
            ViewBag.VB = "ViewBag";
            TempData["TD"] = "TempData";
            return View();
        }
        public IActionResult Contact()
        {
            
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
      
    }
}