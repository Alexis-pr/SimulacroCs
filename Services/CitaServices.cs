using Microsoft.EntityFrameworkCore;
using SimulacroCS.Data;
using SimulacroCS.DTOs;
using SimulacroCS.Interfaces;
using SimulacroCS.Models;

namespace SimulacroCS.Services;

public class CitaServices : ICitaServices
{
    private readonly AppDbContext _context;
    private readonly IEmailServices _email;

    public CitaServices(AppDbContext context, IEmailServices email)
    {
        _context = context;
        _email = email;
    }

    // =========================
    // GET ALL
    // =========================
    public async Task<List<Cita>> GetAll()
    {
        return await _context.Citas
            .Include(c => c.Mascota)
            .Include(c => c.Propietario)
            .Include(c => c.Veterinario)
            .Include(c => c.Tratamiento)
            .ToListAsync();
    }

    // =========================
    // GET BY ID
    // =========================
    public async Task<Cita> GetById(int id)
    {
        return await _context.Citas
            .Include(c => c.Mascota)
            .Include(c => c.Propietario)
            .Include(c => c.Veterinario)
            .Include(c => c.Tratamiento)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    // =========================
    // CREAR CITA
    // =========================
    public async Task Crear(CitaDto dto)
    {
        if (dto.HoraFin <= dto.HoraInicio)
            throw new Exception("La hora fin debe ser mayor a la hora inicio");

        if (dto.Fecha < DateTime.Today)
            throw new Exception("No se permiten fechas pasadas");

        // Validar choque veterinario
        var choqueVet = await _context.Citas.AnyAsync(c =>
            c.VeterinarioId == dto.VeterinarioId &&
            c.Fecha == dto.Fecha &&
            (
                (dto.HoraInicio >= c.HoraInicio && dto.HoraInicio < c.HoraFin) ||
                (dto.HoraFin > c.HoraInicio && dto.HoraFin <= c.HoraFin)
            )
        );

        if (choqueVet)
            throw new Exception("El veterinario ya tiene una cita en ese horario");

        // Validar choque mascota
        var choqueMascota = await _context.Citas.AnyAsync(c =>
            c.MascotaId == dto.MascotaId &&
            c.Fecha == dto.Fecha &&
            (
                (dto.HoraInicio >= c.HoraInicio && dto.HoraInicio < c.HoraFin) ||
                (dto.HoraFin > c.HoraInicio && dto.HoraFin <= c.HoraFin)
            )
        );

        if (choqueMascota)
            throw new Exception("La mascota ya tiene una cita en ese horario");

        var cita = new Cita
        {
            MascotaId = dto.MascotaId,
            PropietarioId = dto.PropietarioId,
            VeterinarioId = dto.VeterinarioId,
            Fecha = dto.Fecha,
            HoraInicio = dto.HoraInicio,
            HoraFin = dto.HoraFin,
            Estado = "Programada"
        };

        _context.Citas.Add(cita);
        await _context.SaveChangesAsync();

        // CORREO
        var propietario = await _context.Propietarios.FindAsync(dto.PropietarioId);

        if (propietario != null)
        {
            await _email.EnviarCorreo(
                propietario.EmailOwner,
                "Cita programada 🐶",
                $"Su cita ha sido programada para el {dto.Fecha} de {dto.HoraInicio} a {dto.HoraFin}"
            );
        }
    }

    // =========================
    // CAMBIAR ESTADO
    // =========================
    public async Task CambiarEstado(int id, string estado)
    {
        var cita = await _context.Citas
            .Include(c => c.Propietario)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cita == null)
            throw new Exception("Cita no encontrada");

        cita.Estado = estado;

        await _context.SaveChangesAsync();

        // CORREOS SEGÚN ESTADO
        if (estado == "Cancelada")
        {
            await _email.EnviarCorreo(
                cita.Propietario.EmailOwner,
                "Cita cancelada ❌",
                "Su cita ha sido cancelada."
            );
        }

        if (estado == "Atendida")
        {
            await _email.EnviarCorreo(
                cita.Propietario.EmailOwner,
                "Cita atendida 🐾",
                "Su cita ha sido atendida correctamente."
            );
        }
    }
}