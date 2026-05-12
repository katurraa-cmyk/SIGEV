using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SIGEV.Models;
using SIGEV.Helpers;
using System.Linq;

namespace SIGEV.Controllers
{
    public class MantenimientoController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public MantenimientoController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        // Listar mantenimientos
        public IActionResult Index()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            var mantenimientos = _context.Mantenimientos
                .Include(m => m.Vehiculo)
                .Include(m => m.Detalles)
                .ThenInclude(d => d.Repuesto)
                .ToList();
            
            return View(mantenimientos);
        }
        
        // Formulario para crear mantenimiento
        [HttpGet]
        public IActionResult Create()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            ViewBag.Repuestos = _context.Repuestos.ToList();
            return View();
        }
        
        // Guardar mantenimiento
        [HttpPost]
        public IActionResult Create(Mantenimiento mantenimiento, int[] repuestoIds, int[] cantidades)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            if (ModelState.IsValid)
            {
                _context.Mantenimientos.Add(mantenimiento);
                _context.SaveChanges();
                
                // Guardar detalles (repuestos usados)
                if (repuestoIds != null && cantidades != null)
                {
                    for (int i = 0; i < repuestoIds.Length; i++)
                    {
                        if (repuestoIds[i] > 0 && cantidades[i] > 0)
                        {
                            var repuesto = _context.Repuestos.Find(repuestoIds[i]);
                            var costoUnitario = repuesto?.CostoUnitario ?? 0;
                            
                            var detalle = new DetalleMantenimiento
                            {
                                IdMantenimiento = mantenimiento.IdMantenimiento,
                                IdRepuesto = repuestoIds[i],
                                Cantidad = cantidades[i],
                                CostoUnitario = costoUnitario
                            };
                            _context.DetallesMantenimiento.Add(detalle);
                        }
                    }
                    _context.SaveChanges();
                }
                
                return RedirectToAction("Index");
            }
            
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            ViewBag.Repuestos = _context.Repuestos.ToList();
            return View(mantenimiento);
        }
        
        // ✅ Editar mantenimiento - GET
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            var mantenimiento = _context.Mantenimientos.Find(id);
            if (mantenimiento == null)
                return NotFound();
            
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View(mantenimiento);
        }
        
        //  Editar mantenimiento - POST
        [HttpPost]
        public IActionResult Edit(Mantenimiento mantenimiento)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            if (ModelState.IsValid)
            {
                _context.Mantenimientos.Update(mantenimiento);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View(mantenimiento);
        }
        
        // Ver detalles de un mantenimiento
        [HttpGet]
        public IActionResult Details(int id)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            var mantenimiento = _context.Mantenimientos
                .Include(m => m.Vehiculo)
                .Include(m => m.Detalles)
                .ThenInclude(d => d.Repuesto)
                .FirstOrDefault(m => m.IdMantenimiento == id);
            
            if (mantenimiento == null)
                return NotFound();
            
            return View(mantenimiento);
        }
        
        // Eliminar mantenimiento
        public IActionResult Delete(int id)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            var mantenimiento = _context.Mantenimientos.Find(id);
            if (mantenimiento != null)
            {
                _context.Mantenimientos.Remove(mantenimiento);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
