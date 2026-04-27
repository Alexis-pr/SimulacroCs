using System.ComponentModel.DataAnnotations;

namespace SimulacroCS.DTOs;

public class PropietarioDto
{
    public required string DocumentOwner { get; set; }
    public required string NameOwner { get; set; }
    public required string PhoneOwner { get; set; }
    public required string EmailOwner { get; set; }
}