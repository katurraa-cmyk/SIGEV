using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGEV.Models;
using SIGEV.Helpers;

namespace SIGEV.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public VehiculoController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public IActionResult Index()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            var vehiculos = _context.Vehiculos.ToList();
            return View(vehiculos);
        }
        
        [HttpGet]
        public IActionResult Create()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");

            return View();
        }
        
        [HttpPost]
        public IActionResult Create(Vehiculo vehiculo)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                _context.Vehiculos.Add(vehiculo);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(vehiculo);
        }
        
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");

            var vehiculo = _context.Vehiculos.Find(id);
            if (vehiculo == null)
                return NotFound();
            return View(vehiculo);
        }
        
        [HttpPost]
        public IActionResult Edit(Vehiculo vehiculo)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                _context.Vehiculos.Update(vehiculo);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(vehiculo);
        }
        
        public IActionResult Delete(int id)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");

            var vehiculo = _context.Vehiculos.Find(id);
            if (vehiculo != null)
            {
                _context.Vehiculos.Remove(vehiculo);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}