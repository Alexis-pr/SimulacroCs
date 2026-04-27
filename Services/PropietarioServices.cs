using Microsoft.EntityFrameworkCore;
using SimulacroCS.Data;
using SimulacroCS.DTOs;
using SimulacroCS.Interfaces;
using SimulacroCS.Models;

namespace SimulacroCS.Services;

public class PropietarioServices : IPropietarioServices
{
    private readonly AppDbContext _context;

    public PropietarioServices(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Propietario>> GetAll()
    {
        return await _context.Propietarios.ToListAsync();
    }

    public async Task<Propietario> GetById(int id)
    {
        var propietario = await _context.Propietarios.FindAsync(id);
        if (propietario == null)
            throw new Exception("No se encontró el propietario");

        return propietario;
    }

    public async Task Crear(PropietarioDto dto)
    {
        if (await _context.Propietarios.AnyAsync(p => p.DocumentOwner == dto.DocumentOwner))
            throw new Exception("El documento ya existe");

        if (await _context.Propietarios.AnyAsync(p => p.EmailOwner == dto.EmailOwner))
            throw new Exception("El correo ya existe");

        var propietario = new Propietario
        {
            DocumentOwner = dto.DocumentOwner,
            NameOwner = dto.NameOwner,
            PhoneOwner = dto.PhoneOwner,
            EmailOwner = dto.EmailOwner
        };

        _context.Propietarios.Add(propietario);
        await _context.SaveChangesAsync();
    }

    public async Task Actualizar(int id, PropietarioDto dto)
    {
        var propietario = await _context.Propietarios.FindAsync(id);

        if (propietario == null)
            throw new Exception("No se encontró el propietario");

        if (await _context.Propietarios.AnyAsync(p => p.DocumentOwner == dto.DocumentOwner && p.Id != id))
            throw new Exception("El documento ya existe");

        if (await _context.Propietarios.AnyAsync(p => p.EmailOwner == dto.EmailOwner && p.Id != id))
            throw new Exception("El correo ya existe");

        propietario.DocumentOwner = dto.DocumentOwner;
        propietario.NameOwner = dto.NameOwner;
        propietario.PhoneOwner = dto.PhoneOwner;
        propietario.EmailOwner = dto.EmailOwner;

        await _context.SaveChangesAsync();
    }

    public async Task Eliminar(int id)
    {
        var propietario = await _context.Propietarios.FindAsync(id);

        if (propietario == null)
            throw new Exception("No se encontró el propietario");

        _context.Propietarios.Remove(propietario);
        await _context.SaveChangesAsync();
    }
}