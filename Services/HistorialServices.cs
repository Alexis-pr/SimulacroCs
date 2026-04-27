using Microsoft.EntityFrameworkCore;
using SimulacroCS.Data;
using SimulacroCS.Interfaces;
using SimulacroCS.Models;

namespace SimulacroCS.Services;

public class HistorialServices : IHistorialServices
{
    private readonly AppDbContext _context;

    public HistorialServices(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Mascota>> GetMascotas()
    {
        return await _context.Mascotas
            .Include(m => m.Propietario)
            .ToListAsync();
    }

    public async Task<Mascota> GetHistorialByMascota(int id)
    {
        return await _context.Mascotas
            .Include(m => m.Propietario)
            .Include(m => m.Citas)
            .ThenInclude(c => c.Veterinario)
            .Include(m => m.Citas)
            .ThenInclude(c => c.Tratamiento)
            .FirstOrDefaultAsync(m => m.Id == id);
    }
}