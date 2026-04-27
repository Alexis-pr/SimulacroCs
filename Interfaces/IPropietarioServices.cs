using SimulacroCS.DTOs;
using SimulacroCS.Models;

namespace SimulacroCS.Interfaces;

public interface IPropietarioServices
{
    Task<List<Propietario>> GetAll();
    Task<Propietario> GetById(int id);
    Task Crear(PropietarioDto dto);
    Task Actualizar(int id, PropietarioDto dto);
    Task Eliminar(int id);
}