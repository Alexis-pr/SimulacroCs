using Microsoft.EntityFrameworkCore;
using SimulacroCS.Data;
using SimulacroCS.Interfaces;

namespace SimulacroCS.Services;

public class ReporteServices : IReporteServices
{
    private readonly AppDbContext _context;

    public ReporteServices(AppDbContext context)
    {
        _context = context;
    }

    // 🩺 Veterinario con más citas
    public async Task<object> VeterinarioConMasCitas()
    {
        var result = await _context.Citas
            .GroupBy(c => c.Veterinario.NameVet)
            .Select(g => new
            {
                Veterinario = g.Key,
                Total = g.Count()
            })
            .OrderByDescending(x => x.Total)
            .FirstOrDefaultAsync();

        return result;
    }

    // 🐶 Mascota con más citas
    public async Task<object> MascotaConMasCitas()
    {
        var result = await _context.Citas
            .GroupBy(c => c.Mascota.NamePet)
            .Select(g => new
            {
                Mascota = g.Key,
                Total = g.Count()
            })
            .OrderByDescending(x => x.Total)
            .FirstOrDefaultAsync();

        return result;
    }

    // ❌ Tasa de inasistencia
    public async Task<double> TasaInasistencia()
    {
        var total = await _context.Citas.CountAsync();

        var inasistencias = await _context.Citas
            .CountAsync(c => c.Estado == "No asistió");

        if (total == 0) return 0;

        return (double)inasistencias / total * 100;
    }
}