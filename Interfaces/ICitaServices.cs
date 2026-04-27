using SimulacroCS.DTOs;
using SimulacroCS.Models;

namespace SimulacroCS.Interfaces;

public interface ICitaServices
{
    Task<List<Cita>> GetAll();
    Task<Cita> GetById(int id);
    Task Crear(CitaDto dto);
    Task CambiarEstado(int id, string estado);
}