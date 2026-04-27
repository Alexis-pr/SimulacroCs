using Microsoft.EntityFrameworkCore;
using SimulacroCS.Data;
using SimulacroCS.DTOs;
using SimulacroCS.Interfaces;
using SimulacroCS.Models;

namespace SimulacroCS.Services;

public class MascotaServices : IMascotaServices
{
    private readonly AppDbContext _context;

    public MascotaServices(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Mascota>> GetAll()
    {
        return await _context.Mascotas
            .Include(m => m.Propietario)
            .ToListAsync();
    }

    public async Task Crear(MascotaDto dto)
    {
        var propietario = await _context.Propietarios.FindAsync(dto.PropietarioId);

        if (propietario == null)
            throw new Exception("El propietario no existe");

        var mascota = new Mascota
        {
            NamePet = dto.NamePet,
            Species = dto.Species,
            Breed = dto.Breed,
            Age = dto.Age,
            Weight = dto.Weight,
            PropietarioId = dto.PropietarioId
        };

        _context.Mascotas.Add(mascota);
        await _context.SaveChangesAsync();
    }
}