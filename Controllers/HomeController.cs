using System.Diagnostics;
using Collage_management_system.Models;
using Microsoft.AspNetCore.Mvc;

namespace Collage_management_system.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Courses()
        {
            return View();
        }

        public IActionResult StudentRegistration()
        {
            return View();
        }

        public IActionResult Departments()
        {
            return View();
        }

        public IActionResult Faculty()
        {
            return View();
        }

        public IActionResult Facilities()
        {
            return View();
        }

        public IActionResult OnlineAdmission()
        {
            return View();
        }


        public IActionResult ContactUs()
        {
            return View();
        }

        public IActionResult Feedback()
        {
            return View();
        }

        public IActionResult AdminLogin()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
