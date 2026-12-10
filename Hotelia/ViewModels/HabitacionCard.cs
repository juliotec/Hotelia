using System.Windows.Media;

namespace Hotelia.ViewModels
{
    public class HabitacionCard
    {
        public int Id { get; set; }

        public string Numero { get; set; } = string.Empty;

        public string Tipo { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

        public string PrecioTexto { get; set; } = string.Empty;

        public string HuespedNombre { get; set; } = string.Empty;

        public string SalidaTexto { get; set; } = string.Empty;

        public Brush EstadoColor { get; set; } = Brushes.Gray;

        public bool EsLimpieza { get; set; }
    }
}
