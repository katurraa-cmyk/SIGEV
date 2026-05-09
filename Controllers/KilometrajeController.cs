using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SIGEV.Helpers;
using SIGEV.Models;
using System;
using System.Linq;

namespace SIGEV.Controllers
{
    public class KilometrajeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KilometrajeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");

            var registros = _context.RegistrosKilometraje
                .Include(r => r.Vehiculo)
                .OrderByDescending(r => r.Fecha)
                .ToList();

            return View(registros);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View(new RegistroKilometraje { Fecha = DateTime.Now });
        }

        [HttpPost]
        public IActionResult Create(RegistroKilometraje registro)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                var ultimo = _context.RegistrosKilometraje
                    .Where(r => r.IdVehiculo == registro.IdVehiculo)
                    .OrderByDescending(r => r.Fecha)
                    .FirstOrDefault();

                registro.KilometrajeRecorrido = ultimo == null
                    ? 0
                    : Math.Max(0, registro.KilometrajeActual - ultimo.KilometrajeActual);

                registro.Operador = string.IsNullOrWhiteSpace(registro.Operador) ? usuario.Nombre : registro.Operador;
                _context.RegistrosKilometraje.Add(registro);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View(registro);
        }
    }
}
