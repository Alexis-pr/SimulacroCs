namespace SimulacroCS.Interfaces;

public interface IEmailServices
{
    Task EnviarCorreo(string destino, string asunto, string mensaje);
}