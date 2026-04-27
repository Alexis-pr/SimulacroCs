using Microsoft.EntityFrameworkCore;
using SimulacroCS.Data;
using SimulacroCS.DTOs;
using SimulacroCS.Interfaces;
using SimulacroCS.Models;

namespace SimulacroCS.Services;

public class VeterinarioServices : IVeterinarioServices
{
    private readonly AppDbContext _context;

    public VeterinarioServices(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Veterinario>> GetAll()
    {
        return await _context.Veterinarios.ToListAsync();
    }

    public async Task Crear(VeterinarioDto dto)
    {
        if (dto.HoraFin <= dto.HoraInicio)
            throw new Exception("Horario inválido");

        bool existe = await _context.Veterinarios.AnyAsync(v =>
            v.NameVet == dto.NameVet &&
            v.Specialty == dto.Specialty
        );

        if (existe)
            throw new Exception("Veterinario ya existe");

        var vet = new Veterinario
        {
            NameVet = dto.NameVet,
            Specialty = dto.Specialty,
            HoraInicio = dto.HoraInicio,
            HoraFin = dto.HoraFin
        };

        _context.Veterinarios.Add(vet);
        await _context.SaveChangesAsync();
    }
}