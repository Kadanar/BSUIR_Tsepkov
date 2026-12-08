using System.Diagnostics;
using BSUIR_Tsepkov.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Tsepkov.UI.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            ViewData["Header"] = "Контрольная работа №1";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(IFormCollection form)
        {
            ViewData["Header"] = "Контрольная работа №1";
            ViewData["Received"] = form
                .Where(f => f.Key != "__RequestVerificationToken")
                .Select(f => $"{f.Key} = {f.Value}")
                .ToList();
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
