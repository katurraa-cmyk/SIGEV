using Microsoft.EntityFrameworkCore;

namespace SIGEV.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        // Tablas existentes
        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<RegistroKilometraje> RegistrosKilometraje { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        
        // Nuevas tablas
        public DbSet<Documento> Documentos { get; set; }
        public DbSet<Repuesto> Repuestos { get; set; }
        public DbSet<Mantenimiento> Mantenimientos { get; set; }
        public DbSet<DetalleMantenimiento> DetallesMantenimiento { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Datos iniciales de roles
            modelBuilder.Entity<Rol>().HasData(
                new Rol { IdRol = 1, NombreRol = "Administrador", Descripcion = "Acceso total" },
                new Rol { IdRol = 2, NombreRol = "Supervisor", Descripcion = "Puede registrar mantenimientos y kilometraje" },
                new Rol { IdRol = 3, NombreRol = "Operador", Descripcion = "Solo puede registrar kilometraje" }
            );
            
            // Los usuarios se crean en Program.cs con contraseñas hasheadas
        }
    }
}