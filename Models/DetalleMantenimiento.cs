using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGEV.Models
{
    public class DetalleMantenimiento
    {
        [Key]
        public int IdDetalle { get; set; }
        
        [ForeignKey("Mantenimiento")]
        public int IdMantenimiento { get; set; }
        public Mantenimiento? Mantenimiento { get; set; }
        
        [ForeignKey("Repuesto")]
        public int IdRepuesto { get; set; }
        public Repuesto? Repuesto { get; set; }
        
        [Required]
        public int Cantidad { get; set; }
        
        [Required]
        public decimal CostoUnitario { get; set; }
    }
}