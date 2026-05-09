using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SIGEV.Models;
using SIGEV.Helpers;
using System.Linq;

namespace SIGEV.Controllers
{
    public class DocumentoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        
        public DocumentoController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }
        
        // Listar documentos
        public IActionResult Index()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            var documentos = _context.Documentos.Include(d => d.Vehiculo).ToList();
            return View(documentos);
        }
        
        // Crear documento - GET
        [HttpGet]
        public IActionResult Create()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View();
        }
        
        // Crear documento - POST (con carga de PDF)
        [HttpPost]
        public async Task<IActionResult> Create(Documento documento, IFormFile? pdfFile)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            if (ModelState.IsValid)
            {
                // Subir archivo PDF si existe
                if (pdfFile != null && pdfFile.Length > 0 && pdfFile.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    // Crear carpeta si no existe
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "documentos_pdf");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);
                    
                    // Generar nombre único
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + pdfFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await pdfFile.CopyToAsync(stream);
                    }
                    
                    documento.ArchivoPDF = "/documentos_pdf/" + uniqueFileName;
                }
                
                _context.Documentos.Add(documento);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View(documento);
        }
        
        // Editar documento - GET
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            var documento = _context.Documentos.Find(id);
            if (documento == null)
                return NotFound();
            
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View(documento);
        }
        
        // Editar documento - POST
        [HttpPost]
        public async Task<IActionResult> Edit(Documento documento, IFormFile? pdfFile)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            if (ModelState.IsValid)
            {
                var documentoExistente = _context.Documentos.Find(documento.IdDocumento);
                if (documentoExistente == null)
                    return NotFound();
                
                documentoExistente.IdVehiculo = documento.IdVehiculo;
                documentoExistente.TipoDocumento = documento.TipoDocumento;
                documentoExistente.FechaEmision = documento.FechaEmision;
                documentoExistente.FechaVencimiento = documento.FechaVencimiento;
                
                // Subir nuevo PDF si se seleccionó uno
                if (pdfFile != null && pdfFile.Length > 0 && pdfFile.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    // Eliminar archivo anterior si existe
                    if (!string.IsNullOrEmpty(documentoExistente.ArchivoPDF))
                    {
                        string oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, 
                            documentoExistente.ArchivoPDF.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                            System.IO.File.Delete(oldFilePath);
                    }
                    
                    // Subir nuevo archivo
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "documentos_pdf");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);
                    
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + pdfFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await pdfFile.CopyToAsync(stream);
                    }
                    
                    documentoExistente.ArchivoPDF = "/documentos_pdf/" + uniqueFileName;
                }
                
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View(documento);
        }
        
        // Eliminar documento
        public IActionResult Delete(int id)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null || usuario.IdRol != 1)
                return RedirectToAction("Login", "Account");
            
            var documento = _context.Documentos.Find(id);
            if (documento != null)
            {
                // Eliminar archivo PDF asociado
                if (!string.IsNullOrEmpty(documento.ArchivoPDF))
                {
                    string filePath = Path.Combine(_webHostEnvironment.WebRootPath, 
                        documento.ArchivoPDF.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }
                
                _context.Documentos.Remove(documento);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}