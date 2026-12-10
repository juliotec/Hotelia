using System;

namespace Hotelia.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        public int HabitacionId { get; set; }

        public Habitacion Habitacion { get; set; }

        public int HuespedId { get; set; }

        public Huesped Huesped { get; set; }

        public DateTime FechaEntrada { get; set; }

        public int Noches { get; set; }

        public decimal TotalReservado { get; set; }
    }
}
