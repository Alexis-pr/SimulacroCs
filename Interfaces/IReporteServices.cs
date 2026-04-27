namespace SimulacroCS.Interfaces;

public interface IReporteServices
{
    Task<object> VeterinarioConMasCitas();
    Task<object> MascotaConMasCitas();
    Task<double> TasaInasistencia();
}