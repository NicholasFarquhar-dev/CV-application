using CV_application.Models;
using CV_application.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CV_application.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(CvDataService.GetCv());
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
