namespace RealState.Models
{
    public class Propiedad
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string ImagenPrincipal { get; set; } = string.Empty;
        public decimal PrecioPorNoche { get; set; }
        public bool Activa { get; set; }
    }
}
