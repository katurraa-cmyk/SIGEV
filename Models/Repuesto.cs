using System.ComponentModel.DataAnnotations;

namespace SIGEV.Models
{
    public class Repuesto
    {
        [Key]
        public int IdRepuesto { get; set; }
        
        [Required]
        public string Nombre { get; set; } = string.Empty;
        
        public string? Descripcion { get; set; }
        public int Stock { get; set; }
        public string? Proveedor { get; set; }
        
        [Required]
        public decimal CostoUnitario { get; set; }  // ← Usamos este nombre
    }
}