using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SIGEV.Models;
using System.Linq;
using SIGEV.Helpers;
using Microsoft.AspNetCore.Identity;

namespace SIGEV.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        
        public AccountController(ApplicationDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }
        
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Email == email && u.Activo);
            
            if (usuario != null)
            {
                var verification = _passwordHasher.VerifyHashedPassword(usuario, usuario.ContraseñaHash, password);
                if (verification == PasswordVerificationResult.Success)
                {
                    usuario.Rol = _context.Roles.Find(usuario.IdRol);
                    HttpContext.Session.SetUsuarioLogueado(usuario);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Error = "Credenciales incorrectas";
                }
            }
            else
            {
                ViewBag.Error = "Credenciales incorrectas";
            }
            
            return View();
        }
        
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}