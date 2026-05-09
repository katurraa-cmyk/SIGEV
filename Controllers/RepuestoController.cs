using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SIGEV.Models;
using SIGEV.Helpers;
using System.Linq;

namespace SIGEV.Controllers
{
    public class RepuestoController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public RepuestoController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public IActionResult Index()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            return View(_context.Repuestos.ToList());
        }
        
        [HttpGet]
        public IActionResult Create()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            return View();
        }
        
        [HttpPost]
        public IActionResult Create(Repuesto repuesto)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            if (ModelState.IsValid)
            {
                _context.Repuestos.Add(repuesto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(repuesto);
        }
        
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            var repuesto = _context.Repuestos.Find(id);
            if (repuesto == null) return NotFound();
            return View(repuesto);
        }
        
        [HttpPost]
        public IActionResult Edit(Repuesto repuesto)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            if (ModelState.IsValid)
            {
                _context.Repuestos.Update(repuesto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(repuesto);
        }
        
        public IActionResult Delete(int id)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            var repuesto = _context.Repuestos.Find(id);
            if (repuesto != null)
            {
                _context.Repuestos.Remove(repuesto);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}