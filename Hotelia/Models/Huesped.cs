namespace Hotelia.Models
{
    public class Huesped
    {
        public int Id { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public string DocumentoIdentidad { get; set; } = string.Empty;

        public string Notas { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}
