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
            ViewData["Message"] = "Welcome!";
            ViewData["MyNumber"] = +923306415111;
            ViewData["Time"] = DateTime.Now;
            ViewData["Students"] = new List<string> { "Fareed", "Khan", "Nazeer" };

            ViewBag.Message = "Welcome!";
            ViewBag.MyNumber = +923306415111;
            ViewBag.Time = DateTime.Now;
            ViewBag.Students = new List<string> { "Fareed", "Khan", "Nazeer" };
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