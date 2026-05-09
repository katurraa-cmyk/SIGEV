using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGEV.Models
{
    public class Mantenimiento
    {
        [Key]
        public int IdMantenimiento { get; set; }

        [ForeignKey("Vehiculo")]
        public int IdVehiculo { get; set; }
        public Vehiculo? Vehiculo { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;

        public string? Descripcion { get; set; }
        public int? KilometrajeAlMomento { get; set; }
        public decimal? CostoTotal { get; set; }

        public List<DetalleMantenimiento> Detalles { get; set; } = new List<DetalleMantenimiento>();
    }
}