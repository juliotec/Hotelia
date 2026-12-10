using Hotelia.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;

namespace Hotelia.Data
{
    public class HotelDbContext : DbContext
    {
        public DbSet<Habitacion> Habitaciones { get; set; }

        public DbSet<Huesped> Huespedes { get; set; }

        public DbSet<Estancia> Estancias { get; set; }

        public DbSet<Reserva> Reservas { get; set; }

        public static string DbPath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db");
            }
        }

        public HotelDbContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Habitacion>()
                .HasIndex(h => h.Numero)
                .IsUnique();

            modelBuilder.Entity<Estancia>()
                .HasOne(e => e.Habitacion)
                .WithMany()
                .HasForeignKey(e => e.HabitacionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Estancia>()
                .HasOne(e => e.Huesped)
                .WithMany()
                .HasForeignKey(e => e.HuespedId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Habitacion)
                .WithMany()
                .HasForeignKey(r => r.HabitacionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Huesped)
                .WithMany()
                .HasForeignKey(r => r.HuespedId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public void Inicializar()
        {
            Database.EnsureCreated();

            if (!Habitaciones.Any())
            {
                Habitaciones.AddRange(
                    new Habitacion { Numero = "101", Tipo = Constants.TipoSencilla, PrecioPorNoche = 50m, Estado = Constants.EstadoDisponible },
                    new Habitacion { Numero = "102", Tipo = Constants.TipoSencilla, PrecioPorNoche = 55m, Estado = Constants.EstadoDisponible },
                    new Habitacion { Numero = "103", Tipo = Constants.TipoSencilla, PrecioPorNoche = 50m, Estado = Constants.EstadoDisponible },
                    new Habitacion { Numero = "201", Tipo = Constants.TipoDoble, PrecioPorNoche = 80m, Estado = Constants.EstadoDisponible },
                    new Habitacion { Numero = "202", Tipo = Constants.TipoDoble, PrecioPorNoche = 85m, Estado = Constants.EstadoDisponible },
                    new Habitacion { Numero = "203", Tipo = Constants.TipoDoble, PrecioPorNoche = 80m, Estado = Constants.EstadoDisponible },
                    new Habitacion { Numero = "301", Tipo = Constants.TipoSuite, PrecioPorNoche = 120m, Estado = Constants.EstadoDisponible },
                    new Habitacion { Numero = "302", Tipo = Constants.TipoSuite, PrecioPorNoche = 150m, Estado = Constants.EstadoDisponible }
                );

                SaveChanges();
            }
        }
    }
}
