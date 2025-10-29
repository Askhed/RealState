namespace RealState.Models
{
    public class Reserva
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Fuente { get; set; } = "Airbnb"; // o "Directa"
    }
}
