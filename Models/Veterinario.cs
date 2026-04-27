using System.ComponentModel.DataAnnotations;

namespace SimulacroCS.Models;

public class Veterinario
{
    public int Id { get; set; }

    public required string NameVet { get; set; }

    public required string Specialty { get; set; }

    public TimeSpan HoraInicio { get; set; }

    public TimeSpan HoraFin { get; set; }

    public List<Cita> Citas { get; set; } = new();
}