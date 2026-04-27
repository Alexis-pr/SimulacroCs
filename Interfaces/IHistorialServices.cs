using SimulacroCS.Models;

namespace SimulacroCS.Interfaces;

public interface IHistorialServices
{
    Task<Mascota> GetHistorialByMascota(int mascotaId);
    Task<List<Mascota>> GetMascotas();
    
}