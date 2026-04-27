using Microsoft.EntityFrameworkCore;
using SimulacroCS.Data;
using SimulacroCS.DTOs;
using SimulacroCS.Interfaces;
using SimulacroCS.Models;

namespace SimulacroCS.Services;

public class TratamientoServices : ITratamientoServices
{
    private readonly AppDbContext _context;

    public TratamientoServices(AppDbContext context)
    {
        _context = context;
    }

    public async Task Crear(TratamientoDto dto)
    {
        var cita = await _context.Citas
            .FirstOrDefaultAsync(c => c.Id == dto.CitaId);

        if (cita == null)
            throw new Exception("La cita no existe");

        if (cita.Estado != "Atendida")
            throw new Exception("Solo se puede asignar tratamiento a citas atendidas");

        var tratamiento = new Tratamiento
        {
            CitaId = dto.CitaId,
            Diagnosis = dto.Diagnosis,
            Observations = dto.Observations
        };

        _context.Tratamientos.Add(tratamiento);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Tratamiento>> GetAll()
    {
        return await _context.Tratamientos
            .Include(t => t.Cita)
            .ThenInclude(c => c.Mascota)
            .ToListAsync();
    }
    
    
    public async Task<List<Tratamiento>> GetByCita(int citaId)
    {
        return await _context.Tratamientos
            .Where(t => t.CitaId == citaId)
            .ToListAsync();
    }
}