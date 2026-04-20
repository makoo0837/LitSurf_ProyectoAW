using Microsoft.AspNetCore.Mvc;
using ProyectoAplicacionWeb.Filters;
using ProyectoAplicacionWeb.Models;
using System.Diagnostics;

namespace ProyectoAplicacionWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Páginas públicas - cualquiera puede verlas sin login
        public IActionResult Index() => View();
        public IActionResult Explorar() => View();
        public IActionResult Recomendaciones() => View();
        public IActionResult Comunidad() => View();
        public IActionResult Privacy() => View();

        // Páginas que SÍ requieren login
        [RequireLogin]
        public IActionResult MisLibros() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}

//using Microsoft.AspNetCore.Mvc;
//using ProyectoAplicacionWeb.Models;
//using System.Diagnostics;

//namespace ProyectoAplicacionWeb.Controllers
//{
//    public class HomeController : Controller
//    {
//        private readonly ILogger<HomeController> _logger;

//        public HomeController(ILogger<HomeController> logger)
//        {
//            _logger = logger;
//        }

//        public IActionResult Index()
//        {
//            return View();
//        }
//        public IActionResult MisLibros()
//        {
//            return View();
//        }
//        public IActionResult Recomendaciones()
//        {
//            return View();
//        }
//        public IActionResult Comunidad()
//        {
//            return View();
//        }
//        public IActionResult Explorar()
//        {
//            return View();
//        }
//        public IActionResult Privacy()
//        {
//            return View();
//        }

//        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//        public IActionResult Error()
//        {
//            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
//        }
//    }
//}
