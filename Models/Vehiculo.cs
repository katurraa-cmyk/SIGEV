using System.ComponentModel.DataAnnotations;

namespace SIGEV.Models
{
    public class Vehiculo
    {
        [Key]
        public int IdVehiculo { get; set; }
        
        [Required(ErrorMessage = "La patente es obligatoria")]
        public string Patente { get; set; } = string.Empty;
        
        public string? NumeroInterno { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int? Año { get; set; }
        public string? AreaResponsable { get; set; }
        public int? KilometrajeInicial { get; set; }
        public bool Activo { get; set; } = true;
    }
}