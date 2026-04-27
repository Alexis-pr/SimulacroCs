using System.ComponentModel.DataAnnotations;

namespace SimulacroCS.Models;

public class Propietario
{
    public int Id { get; set; }

    public required string DocumentOwner { get; set; }
    public required string NameOwner { get; set; }
    public required string PhoneOwner { get; set; }
    public required string EmailOwner { get; set; }
    
    public List<Mascota> Mascotas { get; set; } = new();
}