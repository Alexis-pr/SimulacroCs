using SimulacroCS.DTOs;
using SimulacroCS.Models;

namespace SimulacroCS.Interfaces;

public interface IMascotaServices
{
    Task<List<Mascota>> GetAll();
    Task Crear(MascotaDto dto);
}