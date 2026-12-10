namespace Hotelia.Models
{
    public class Habitacion
    {
        public int Id { get; set; }

        public string Numero { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        public decimal PrecioPorNoche { get; set; }

        public string Estado { get; set; } = Constants.EstadoDisponible;
    }
}
