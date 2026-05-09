using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGEV.Models
{
    public class Documento
    {
        [Key]
        public int IdDocumento { get; set; }
        
        [ForeignKey("Vehiculo")]
        public int IdVehiculo { get; set; }
        public Vehiculo? Vehiculo { get; set; }
        
        [Required(ErrorMessage = "El tipo de documento es obligatorio")]
        public string TipoDocumento { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "La fecha de emisión es obligatoria")]
        public DateTime FechaEmision { get; set; }
        
        [Required(ErrorMessage = "La fecha de vencimiento es obligatoria")]
        public DateTime FechaVencimiento { get; set; }
        
        public string? ArchivoPDF { get; set; } // Ruta del archivo PDF subido
        public string? Estado { get; set; } // Vigente, Por vencer, Vencido
    }
}