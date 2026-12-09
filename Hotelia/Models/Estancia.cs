#nullable enable
using System;

namespace Hotelia.Models
{
    public class Estancia
    {
        public int Id { get; set; }
        public int HabitacionId { get; set; }
        public Habitacion? Habitacion { get; set; }
        public int HuespedId { get; set; }
        public Huesped? Huesped { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalidaPrevista { get; set; }
        public DateTime? FechaSalidaReal { get; set; }
        public int Noches { get; set; }
        public decimal TotalPagado { get; set; }
        public bool Activa { get; set; }
    }
}
