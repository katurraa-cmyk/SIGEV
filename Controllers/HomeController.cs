using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SIGEV.Helpers;
using SIGEV.Models;
using System.Linq;

namespace SIGEV.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public IActionResult Index()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
            {
                return RedirectToAction("Login", "Account");
            }
            
            ViewBag.Usuario = usuario;
            ViewBag.TotalVehiculos = _context.Vehiculos.Count();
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