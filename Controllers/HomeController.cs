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
            ViewData["MyData"] = "This is my data from the controller";
            ViewData["MyData2"] = 10;
            ViewData["Time"] = DateTime.Now;
            ViewData["Students"] = new List<string> { "Fareed", "Khan", "Nazeer" };
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
    }
}