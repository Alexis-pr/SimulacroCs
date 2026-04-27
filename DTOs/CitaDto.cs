using System.ComponentModel.DataAnnotations;

namespace SimulacroCS.DTOs;

public class CitaDto
{
    public int MascotaId { get; set; }
    public int PropietarioId { get; set; }
    public int VeterinarioId { get; set; }

    public DateTime Fecha { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
}