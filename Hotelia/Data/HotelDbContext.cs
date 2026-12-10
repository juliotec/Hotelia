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
                    new Habitacion { Numero = "101", Tipo = "Sencilla", PrecioPorNoche = 50m, Estado = "Disponible" },
                    new Habitacion { Numero = "102", Tipo = "Sencilla", PrecioPorNoche = 55m, Estado = "Disponible" },
                    new Habitacion { Numero = "103", Tipo = "Sencilla", PrecioPorNoche = 50m, Estado = "Disponible" },
                    new Habitacion { Numero = "201", Tipo = "Doble", PrecioPorNoche = 80m, Estado = "Disponible" },
                    new Habitacion { Numero = "202", Tipo = "Doble", PrecioPorNoche = 85m, Estado = "Disponible" },
                    new Habitacion { Numero = "203", Tipo = "Doble", PrecioPorNoche = 80m, Estado = "Disponible" },
                    new Habitacion { Numero = "301", Tipo = "Suite", PrecioPorNoche = 120m, Estado = "Disponible" },
                    new Habitacion { Numero = "302", Tipo = "Suite", PrecioPorNoche = 150m, Estado = "Disponible" }
                );

                SaveChanges();
            }
        }
    }
}
