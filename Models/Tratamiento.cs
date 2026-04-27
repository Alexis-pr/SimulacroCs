namespace SimulacroCS.Models;

public class Tratamiento
{
    public int Id { get; set; }

    public int CitaId { get; set; }
    public Cita Cita { get; set; }

    public string Diagnosis { get; set; }
    public string Observations { get; set; }
}