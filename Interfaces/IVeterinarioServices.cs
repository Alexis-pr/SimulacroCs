using SimulacroCS.DTOs;
using SimulacroCS.Models;

namespace SimulacroCS.Interfaces;

public interface IVeterinarioServices
{
    Task<List<Veterinario>> GetAll();
    Task Crear(VeterinarioDto dto);
}