using Microsoft.EntityFrameworkCore;
using SIGEV.Models;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios MVC
builder.Services.AddControllersWithViews();

// Configurar base de datos SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configurar sesiones
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configurar password hasher
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Crear base de datos automáticamente y usuarios de prueba
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();
    
    // Crear usuarios de prueba con contraseñas hasheadas
    if (!dbContext.Usuarios.Any())
    {
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();
        
        var admin = new Usuario 
        { 
            IdUsuario = 1,
            Nombre = "Administrador", 
            Email = "admin@sigev.cl", 
            IdRol = 1, 
            FechaRegistro = DateTime.Now, 
            Activo = true 
        };
        admin.ContraseñaHash = passwordHasher.HashPassword(admin, "Admin123");
        dbContext.Usuarios.Add(admin);
        
        var supervisor = new Usuario 
        { 
            IdUsuario = 2,
            Nombre = "Supervisor", 
            Email = "supervisor@sigev.cl", 
            IdRol = 2, 
            FechaRegistro = DateTime.Now, 
            Activo = true 
        };
        supervisor.ContraseñaHash = passwordHasher.HashPassword(supervisor, "Supervisor123");
        dbContext.Usuarios.Add(supervisor);
        
        var operador = new Usuario 
        { 
            IdUsuario = 3,
            Nombre = "Operador", 
            Email = "operador@sigev.cl", 
            IdRol = 3, 
            FechaRegistro = DateTime.Now, 
            Activo = true 
        };
        operador.ContraseñaHash = passwordHasher.HashPassword(operador, "Operador123");
        dbContext.Usuarios.Add(operador);
        
        dbContext.SaveChanges();
    }
}

app.Run();