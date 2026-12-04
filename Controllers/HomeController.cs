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
            var StudentData = new List<StudentModel>
            {
                new StudentModel {Name="Fareed",RollNumber=101,Gnder="Male",Standerd="12th"},
                 new StudentModel {Name="Iman",RollNumber=120,Gnder="Female",Standerd="3th"},
                new StudentModel {Name="Nazeer",RollNumber=112,Gnder="Male",Standerd="6th"},
                new StudentModel {Name="Basheer",RollNumber=120,Gnder="Male",Standerd="4th"},
                new StudentModel {Name="Zaheer",RollNumber=150,Gnder="Male",Standerd="2th"},
            }; 


            return View(StudentData); 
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