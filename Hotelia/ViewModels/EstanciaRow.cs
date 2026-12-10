namespace Hotelia.ViewModels
{
    public class EstanciaRow
    {
        public int Id { get; set; }

        public string Numero { get; set; } = string.Empty;

        public string HuespedNombre { get; set; } = string.Empty;

        public string FechaEntradaTexto { get; set; } = string.Empty;

        public string FechaSalidaTexto { get; set; } = string.Empty;

        public int Noches { get; set; }

        public string TotalTexto { get; set; } = string.Empty;

        public bool Vencida { get; set; }
    }
}
