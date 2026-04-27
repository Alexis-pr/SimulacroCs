using System.ComponentModel.DataAnnotations;

namespace SimulacroCS.DTOs;

public class VeterinarioDto
{
    [Required]
    public string NameVet { get; set; }

    [Required]
    public string Specialty { get; set; }

    [Required]
    public TimeSpan HoraInicio { get; set; }

    [Required]
    public TimeSpan HoraFin { get; set; }
}