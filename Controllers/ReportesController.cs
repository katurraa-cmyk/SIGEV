using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SIGEV.Models;
using SIGEV.Helpers;
using System.Linq;
using OfficeOpenXml;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;

namespace SIGEV.Controllers
{
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
            
            // ✅ Configuración correcta de EPPlus para versión 7+
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            
            // ✅ Configuración de QuestPDF para uso comunitario
            QuestPDF.Settings.License = LicenseType.Community;
        }
        
        public IActionResult Index()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            return View();
        }
        
        public IActionResult DocumentosVencidos()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            var hoy = DateTime.Now;
            var docs = _context.Documentos.Include(d => d.Vehiculo).ToList();
            var vencidos = docs.Where(d => d.FechaVencimiento < hoy).ToList();
            
            return View(vencidos);
        }
        
        public IActionResult HistorialMantenimiento()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            var mantenimientos = _context.Mantenimientos
                .Include(m => m.Vehiculo)
                .OrderByDescending(m => m.Fecha)
                .ToList();
            
            return View(mantenimientos);
        }
        
        public IActionResult KilometrajePorVehiculo(int? idVehiculo)
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            
            var query = _context.RegistrosKilometraje.Include(r => r.Vehiculo).AsQueryable();
            if (idVehiculo.HasValue && idVehiculo.Value > 0)
                query = query.Where(r => r.IdVehiculo == idVehiculo.Value);
            
            return View(query.OrderByDescending(r => r.Fecha).ToList());
        }
        
        public IActionResult ExportarExcelDocumentos()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            var documentos = _context.Documentos.Include(d => d.Vehiculo).ToList();
            
            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Documentos");
                
                ws.Cells[1, 1].Value = "Vehículo";
                ws.Cells[1, 2].Value = "Tipo Documento";
                ws.Cells[1, 3].Value = "Fecha Emisión";
                ws.Cells[1, 4].Value = "Fecha Vencimiento";
                ws.Cells[1, 5].Value = "Estado";
                
                for (int i = 0; i < documentos.Count; i++)
                {
                    ws.Cells[i + 2, 1].Value = documentos[i].Vehiculo?.Patente;
                    ws.Cells[i + 2, 2].Value = documentos[i].TipoDocumento;
                    ws.Cells[i + 2, 3].Value = documentos[i].FechaEmision.ToString("dd/MM/yyyy");
                    ws.Cells[i + 2, 4].Value = documentos[i].FechaVencimiento.ToString("dd/MM/yyyy");
                    ws.Cells[i + 2, 5].Value = documentos[i].FechaVencimiento < DateTime.Now ? "VENCIDO" : "Vigente";
                }
                
                ws.Cells.AutoFitColumns();
                var stream = new MemoryStream(package.GetAsByteArray());
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Documentos.xlsx");
            }
        }
        
        public IActionResult ExportarExcelMantenimientos()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");
            
            var mantenimientos = _context.Mantenimientos.Include(m => m.Vehiculo).ToList();
            
            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Mantenimientos");
                
                ws.Cells[1, 1].Value = "Vehículo";
                ws.Cells[1, 2].Value = "Fecha";
                ws.Cells[1, 3].Value = "Descripción";
                ws.Cells[1, 4].Value = "Km al momento";
                ws.Cells[1, 5].Value = "Costo Total";
                
                for (int i = 0; i < mantenimientos.Count; i++)
                {
                    ws.Cells[i + 2, 1].Value = mantenimientos[i].Vehiculo?.Patente;
                    ws.Cells[i + 2, 2].Value = mantenimientos[i].Fecha.ToString("dd/MM/yyyy");
                    ws.Cells[i + 2, 3].Value = mantenimientos[i].Descripcion;
                    ws.Cells[i + 2, 4].Value = mantenimientos[i].KilometrajeAlMomento;
                    ws.Cells[i + 2, 5].Value = mantenimientos[i].CostoTotal;
                }
                
                ws.Cells.AutoFitColumns();
                var stream = new MemoryStream(package.GetAsByteArray());
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mantenimientos.xlsx");
            }
        }

        public IActionResult ExportarPdfDocumentos()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");

            var documentos = _context.Documentos.Include(d => d.Vehiculo).ToList();
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Text("Reporte de Documentos").FontSize(16).SemiBold().AlignCenter();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(90);
                            columns.ConstantColumn(90);
                            columns.ConstantColumn(70);
                            columns.ConstantColumn(70);
                            columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Vehículo");
                            header.Cell().Element(CellStyle).Text("Tipo");
                            header.Cell().Element(CellStyle).Text("Emisión");
                            header.Cell().Element(CellStyle).Text("Vencimiento");
                            header.Cell().Element(CellStyle).Text("Estado");
                        });

                        foreach (var item in documentos)
                        {
                            var estado = item.FechaVencimiento < DateTime.Now ? "VENCIDO" : "Vigente";
                            table.Cell().Element(CellStyle).Text(item.Vehiculo?.Patente ?? "-");
                            table.Cell().Element(CellStyle).Text(item.TipoDocumento);
                            table.Cell().Element(CellStyle).Text(item.FechaEmision.ToString("dd/MM/yyyy"));
                            table.Cell().Element(CellStyle).Text(item.FechaVencimiento.ToString("dd/MM/yyyy"));
                            table.Cell().Element(CellStyle).Text(estado);
                        }

                        static IContainer CellStyle(IContainer container)
                        {
                            return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5);
                        }
                    });

                    page.Footer().AlignCenter().Text($"SIGEV - Generado el {DateTime.Now:dd/MM/yyyy HH:mm}");
                });
            });

            var content = document.GeneratePdf();
            return File(content, "application/pdf", "Documentos.pdf");
        }

        public IActionResult ExportarPdfMantenimientos()
        {
            var usuario = HttpContext.Session.GetUsuarioLogueado();
            if (usuario == null)
                return RedirectToAction("Login", "Account");

            var mantenimientos = _context.Mantenimientos.Include(m => m.Vehiculo).ToList();
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Text("Reporte de Mantenimientos").FontSize(16).SemiBold().AlignCenter();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(90);
                            columns.ConstantColumn(70);
                            columns.RelativeColumn();
                            columns.ConstantColumn(55);
                            columns.ConstantColumn(60);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Vehículo");
                            header.Cell().Element(CellStyle).Text("Fecha");
                            header.Cell().Element(CellStyle).Text("Descripción");
                            header.Cell().Element(CellStyle).Text("Km");
                            header.Cell().Element(CellStyle).Text("Costo");
                        });

                        foreach (var item in mantenimientos)
                        {
                            table.Cell().Element(CellStyle).Text(item.Vehiculo?.Patente ?? "-");
                            table.Cell().Element(CellStyle).Text(item.Fecha.ToString("dd/MM/yyyy"));
                            table.Cell().Element(CellStyle).Text(item.Descripcion ?? "-");
                            table.Cell().Element(CellStyle).Text(item.KilometrajeAlMomento?.ToString() ?? "-");
                            table.Cell().Element(CellStyle).Text(item.CostoTotal.HasValue ? item.CostoTotal.Value.ToString("C") : "-");
                        }

                        static IContainer CellStyle(IContainer container)
                        {
                            return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5);
                        }
                    });

                    page.Footer().AlignCenter().Text($"SIGEV - Generado el {DateTime.Now:dd/MM/yyyy HH:mm}");
                });
            });

            var content = document.GeneratePdf();
            return File(content, "application/pdf", "Mantenimientos.pdf");
        }
    }
}