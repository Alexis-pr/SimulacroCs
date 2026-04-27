using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimulacroCS.Models;

public class Mascota
{
    public int Id { get; set; }

    public required string NamePet { get; set; }
    public required string Species { get; set; }
    public string? Breed { get; set; }
    public int Age { get; set; }
    public double Weight { get; set; }

    // 🔑 FK
    public int PropietarioId { get; set; }

    // 🔗 Navegación
    public Propietario Propietario { get; set; }
    public List<Cita> Citas { get; set; } = new();
}