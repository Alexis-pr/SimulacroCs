using SimulacroCS.DTOs;
using SimulacroCS.Models;

namespace SimulacroCS.Interfaces;

public interface ITratamientoServices
{
    Task Crear(TratamientoDto dto);
    Task<List<Tratamiento>> GetByCita(int citaId);

    Task<List<Tratamiento>> GetAll();
}