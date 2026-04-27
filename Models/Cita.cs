    namespace SimulacroCS.Models;

    public class Cita
    {
        public int Id { get; set; }

        public int MascotaId { get; set; }
        public Mascota Mascota { get; set; }

        public int PropietarioId { get; set; }
        public Propietario Propietario { get; set; }

        public int VeterinarioId { get; set; }
        public Veterinario Veterinario { get; set; }

        public DateTime Fecha { get; set; }

        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }

        public string Estado { get; set; } = "Programada";
        
        public Tratamiento Tratamiento { get; set; }
        
        
    }