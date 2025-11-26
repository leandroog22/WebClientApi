using Microsoft.AspNetCore.Mvc;

namespace WebCliente.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // obtener rol desde session
            var rol = HttpContext.Session.GetString("userType") ?? "Desconocido";

            ViewBag.Rol = rol;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}