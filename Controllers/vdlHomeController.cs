using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VuDucLong_231230830_de01.Models;

namespace VuDucLong_231230830_de01.Controllers
{
    public class vdlHomeController : Controller
    {
        private readonly ILogger<vdlHomeController> _logger;

        public vdlHomeController(ILogger<vdlHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult vdlIndex()
        {
            return View();
        }

        public IActionResult vdlPrivacy()
        {
            return View();

        }

        public IActionResult vdlContact()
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
