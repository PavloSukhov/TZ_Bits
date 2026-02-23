using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TZ_Bits_Orchestra.Models;

namespace TZ_Bits_Orchestra.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult CSVfield()
        {
            return View();
        }

        public IActionResult NewCSV()
        {
            return View();
        }

        public IActionResult EditCSV()
        {
            return View();
        }

        public IActionResult Privacy()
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
