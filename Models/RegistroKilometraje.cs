using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGEV.Models
{
    public class RegistroKilometraje
    {
        [Key]
        public int IdRegistro { get; set; }
        
        [ForeignKey("Vehiculo")]
        public int IdVehiculo { get; set; }
        public Vehiculo? Vehiculo { get; set; }
        
        public DateTime Fecha { get; set; } = DateTime.Now;
        public int KilometrajeActual { get; set; }
        public int? KilometrajeRecorrido { get; set; }
        public string? Operador { get; set; }
    }
}