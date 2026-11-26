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
            return View();
        }

        // Yahan Display method add kar diya
        public string Display()
        {
            return "Hello, World!";
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}