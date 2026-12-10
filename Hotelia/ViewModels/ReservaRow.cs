namespace Hotelia.ViewModels
{
    public class ReservaRow
    {
        public int Id { get; set; }

        public string Numero { get; set; } = string.Empty;

        public string HuespedNombre { get; set; } = string.Empty;

        public string FechaEntradaTexto { get; set; } = string.Empty;

        public int Noches { get; set; }

        public string TotalTexto { get; set; } = string.Empty;
    }
}
