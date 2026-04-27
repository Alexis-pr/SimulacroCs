using Microsoft.EntityFrameworkCore;
using SimulacroCS.Models;

namespace SimulacroCS.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Propietario> Propietarios { get; set; }
    public DbSet<Mascota> Mascotas { get; set; }
    public DbSet<Cita> Citas { get; set; }
    public DbSet<Veterinario> Veterinarios { get; set; }
 
    public DbSet<Tratamiento> Tratamientos { get; set; }
 
    
    
}