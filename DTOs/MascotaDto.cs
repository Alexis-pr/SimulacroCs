using System.ComponentModel.DataAnnotations;

namespace SimulacroCS.DTOs;

public class MascotaDto
{
    [Required]
    public string NamePet { get; set; }

    [Required]
    public string Species { get; set; }

    public string? Breed { get; set; }

    public int Age { get; set; }

    public double Weight { get; set; }

    [Required]
    public int PropietarioId { get; set; }
}