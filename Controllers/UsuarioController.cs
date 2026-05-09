using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SIGEV.Models;
using SIGEV.Helpers;
using System.Linq;

namespace SIGEV.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public UsuarioController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        // Listar usuarios (solo Administrador)
        public IActionResult Index()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            // ✅ Ahora funciona porque agregamos using Microsoft.EntityFrameworkCore
            var usuarios = _context.Usuarios.Include(u => u.Rol).ToList();
            return View(usuarios);
        }
        
        [HttpGet]
        public IActionResult Create()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            ViewBag.Roles = _context.Roles.ToList();
            return View();
        }
        
        [HttpPost]
        public IActionResult Create(Usuario nuevoUsuario)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            if (ModelState.IsValid)
            {
                if (_context.Usuarios.Any(u => u.Email == nuevoUsuario.Email))
                {
                    ModelState.AddModelError("Email", "El email ya está registrado");
                    ViewBag.Roles = _context.Roles.ToList();
                    return View(nuevoUsuario);
                }
                
                nuevoUsuario.FechaRegistro = DateTime.Now;
                nuevoUsuario.Activo = true;
                _context.Usuarios.Add(nuevoUsuario);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            
            ViewBag.Roles = _context.Roles.ToList();
            return View(nuevoUsuario);
        }
        
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            var usuarioEditar = _context.Usuarios.Find(id);
            if (usuarioEditar == null)
                return NotFound();
            
            ViewBag.Roles = _context.Roles.ToList();
            return View(usuarioEditar);
        }
        
        [HttpPost]
        public IActionResult Edit(Usuario usuarioEditado)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            if (ModelState.IsValid)
            {
                var usuarioExistente = _context.Usuarios.Find(usuarioEditado.IdUsuario);
                if (usuarioExistente == null)
                    return NotFound();
                
                usuarioExistente.Nombre = usuarioEditado.Nombre;
                usuarioExistente.Email = usuarioEditado.Email;
                usuarioExistente.IdRol = usuarioEditado.IdRol;
                usuarioExistente.Activo = usuarioEditado.Activo;
                
                if (!string.IsNullOrEmpty(usuarioEditado.ContraseñaHash))
                {
                    usuarioExistente.ContraseñaHash = usuarioEditado.ContraseñaHash;
                }
                
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            
            ViewBag.Roles = _context.Roles.ToList();
            return View(usuarioEditado);
        }
        
        public IActionResult Delete(int id)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            var usuarioEliminar = _context.Usuarios.Find(id);
            if (usuarioEliminar != null)
            {
                _context.Usuarios.Remove(usuarioEliminar);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}