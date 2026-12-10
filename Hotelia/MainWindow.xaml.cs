using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Hotelia.Data;
using Hotelia.Models;
using Hotelia.ViewModels;
using Hotelia.Views;
using Microsoft.EntityFrameworkCore;

namespace Hotelia
{
    public partial class MainWindow : Window
    {
        private const string TipoSencilla = "Sencilla";
        private const string TipoDoble = "Doble";
        private const string TipoSuite = "Suite";
        private const string EstadoDisponible = "Disponible";
        private const string EstadoOcupada = "Ocupada";
        private const string EstadoLimpieza = "Limpieza";

        private readonly Brush colorDisponible = new SolidColorBrush(Color.FromRgb(0x10, 0xB9, 0x81));
        private readonly Brush colorOcupada = new SolidColorBrush(Color.FromRgb(0x3B, 0x82, 0xF6));
        private readonly Brush colorLimpieza = new SolidColorBrush(Color.FromRgb(0xF5, 0x9E, 0x0B));

        private int habitacionEditandoId = 0;
        private int huespedEditandoId = 0;

        public MainWindow()
        {
            InitializeComponent();

            using (var db = new HotelDbContext())
            {
                db.Inicializar();
            }

            habTipo.ItemsSource = new[] { TipoSencilla, TipoDoble, TipoSuite };
            habTipo.SelectedIndex = 0;
            habEstado.ItemsSource = new[] { EstadoDisponible, EstadoOcupada, EstadoLimpieza };
            habEstado.SelectedIndex = 0;

            comboHabitacion.SelectionChanged += ComboHabitacionSelectionChanged;
            comboHuesped.SelectionChanged += ComboHuespedSelectionChanged;
            txtNoches.TextChanged += TxtNochesTextChanged;

            CargarHuespedesCombo();
            CargarHabitacionesCombo();
            ActualizarTotalCheckIn();
            MostrarVistaTablero();
        }

        // ---------- Navegacion ----------
        private void MostrarVistaTablero()
        {
            ActivarNav(navTablero);
            tableroView.Visibility = Visibility.Visible;
            checkInView.Visibility = Visibility.Collapsed;
            habitacionesView.Visibility = Visibility.Collapsed;
            huespedesView.Visibility = Visibility.Collapsed;
            RefreshTablero();
        }

        private void MostrarVistaCheckIn()
        {
            ActivarNav(navCheckIn);
            tableroView.Visibility = Visibility.Collapsed;
            checkInView.Visibility = Visibility.Visible;
            habitacionesView.Visibility = Visibility.Collapsed;
            huespedesView.Visibility = Visibility.Collapsed;
            CargarHuespedesCombo();
            CargarHabitacionesCombo();
            ActualizarTotalCheckIn();
            RefreshEstancias();
        }

        private void MostrarVistaHabitaciones()
        {
            ActivarNav(navHabitaciones);
            tableroView.Visibility = Visibility.Collapsed;
            checkInView.Visibility = Visibility.Collapsed;
            habitacionesView.Visibility = Visibility.Visible;
            huespedesView.Visibility = Visibility.Collapsed;
            LimpiarFormularioHab();
            RefreshHabitaciones();
        }

        private void MostrarVistaHuespedes()
        {
            ActivarNav(navHuespedes);
            tableroView.Visibility = Visibility.Collapsed;
            checkInView.Visibility = Visibility.Collapsed;
            habitacionesView.Visibility = Visibility.Collapsed;
            huespedesView.Visibility = Visibility.Visible;
            LimpiarFormularioHuesped();
            RefreshHuespedes();
            RefreshHistorial();
        }

        private void ActivarNav(Button activo)
        {
            var botones = new[] { navTablero, navCheckIn, navHabitaciones, navHuespedes };

            foreach (var boton in botones)
            {
                boton.Style = (boton == activo) ? (Style)FindResource("NavButtonActive") : (Style)FindResource("NavButton");
            }
        }

        private void NavTableroClick(object sender, RoutedEventArgs e)
        {
            MostrarVistaTablero();
        }

        private void NavCheckInClick(object sender, RoutedEventArgs e)
        {
            MostrarVistaCheckIn();
        }

        private void NavHabitacionesClick(object sender, RoutedEventArgs e)
        {
            MostrarVistaHabitaciones();
        }

        private void NavHuespedesClick(object sender, RoutedEventArgs e)
        {
            MostrarVistaHuespedes();
        }

        private void ComboHabitacionSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ActualizarTotalCheckIn();
        }

        private void ComboHuespedSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ActualizarTotalCheckIn();
        }

        private void TxtNochesTextChanged(object sender, TextChangedEventArgs e)
        {
            ActualizarTotalCheckIn();
        }

        // ---------- Tablero ----------
        private void RefreshTablero()
        {
            using var db = new HotelDbContext();
            var habitaciones = db.Habitaciones.OrderBy(h => h.Numero).ToList();
            var estancias = db.Estancias.ToList();
            var disponibles = habitaciones.Count(h => h.Estado == EstadoDisponible);
            var ocupadas = habitaciones.Count(h => h.Estado == EstadoOcupada);
            var limpieza = habitaciones.Count(h => h.Estado == EstadoLimpieza);
            var hoy = DateTime.Today;
            var ingresos = estancias
                .Where(e => e.FechaSalidaReal.HasValue && e.FechaSalidaReal.Value.Date == hoy)
                .Sum(e => e.TotalPagado);

            counterDisponibles.Text = disponibles.ToString();
            counterOcupadas.Text = ocupadas.ToString();
            counterLimpieza.Text = limpieza.ToString();
            counterIngresos.Text = "$" + ingresos.ToString("0.00");

            var cards = habitaciones.Select(h => new HabitacionCard
            {
                Id = h.Id,
                Numero = h.Numero,
                Tipo = h.Tipo,
                PrecioPorNoche = h.PrecioPorNoche,
                Estado = h.Estado,
                PrecioTexto = "$" + h.PrecioPorNoche.ToString("0.00") + " / noche",
                EstadoColor = ColorParaEstado(h.Estado),
                EsLimpieza = h.Estado == EstadoLimpieza
            }).ToList();

            tableroItems.ItemsSource = cards;
        }

        private Brush ColorParaEstado(string estado)
        {
            if (estado == EstadoDisponible)
            {
                return colorDisponible;
            }

            if (estado == EstadoOcupada)
            {
                return colorOcupada;
            }

            if (estado == EstadoLimpieza)
            {
                return colorLimpieza;
            }

            return Brushes.Gray;
        }

        private void BtnLiberarClick(object sender, RoutedEventArgs e)
        {
            if (sender is not Button boton)
            {
                return;
            }

            var id = boton.Tag as int?;

            if (id == null)
            {
                return;
            }

            using var db = new HotelDbContext();
            var habitacion = db.Habitaciones.FirstOrDefault(h => h.Id == id.Value);

            if (habitacion != null)
            {
                habitacion.Estado = EstadoDisponible;
                db.SaveChanges();
            }

            RefreshTablero();
        }

        // ---------- Check-In / Check-Out ----------
        private void CargarHuespedesCombo()
        {
            using var db = new HotelDbContext();
            var items = db.Huespedes
                .OrderBy(h => h.NombreCompleto)
                .Select(h => new ComboHuespedItem { Id = h.Id, Display = h.NombreCompleto })
                .ToList();

            comboHuesped.ItemsSource = items;
            comboHuesped.SelectedIndex = -1;
        }

        private void CargarHabitacionesCombo()
        {
            using var db = new HotelDbContext();
            var items = db.Habitaciones
                .Where(h => h.Estado == EstadoDisponible)
                .OrderBy(h => h.Numero)
                .Select(h => new ComboHabItem { Id = h.Id, Display = h.Numero + " - " + h.Tipo + " ($" + h.PrecioPorNoche.ToString("0.00") + ")" })
                .ToList();

            comboHabitacion.ItemsSource = items;
            comboHabitacion.SelectedIndex = -1;
        }

        private void ActualizarTotalCheckIn()
        {
            var precio = 0m;

            if (comboHabitacion.SelectedItem is ComboHabItem habitacionItem)
            {
                using var db = new HotelDbContext();
                var habitacion = db.Habitaciones.FirstOrDefault(h => h.Id == habitacionItem.Id);

                if (habitacion != null)
                {
                    precio = habitacion.PrecioPorNoche;
                }
            }

            var noches = 1;

            if (!int.TryParse(txtNoches.Text, out var nochesLeidas) || nochesLeidas < 1)
            {
                noches = 1;
            }
            else
            {
                noches = nochesLeidas;
            }

            lblTotal.Text = "$" + (precio * noches).ToString("0.00");
        }



        private void BtnCheckInClick(object sender, RoutedEventArgs e)
        {
            if (comboHabitacion.SelectedItem is not ComboHabItem habitacionItem)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Seleccione una habitacion disponible.", TipoIcono.Aviso);
                return;
            }

            var noches = 1;

            if (!int.TryParse(txtNoches.Text, out var nochesLeidas) || nochesLeidas < 1)
            {
                noches = 1;
            }
            else
            {
                noches = nochesLeidas;
            }

            using var db = new HotelDbContext();
            var huespedId = 0;

            if (comboHuesped.SelectedItem is ComboHuespedItem huespedSeleccionado)
            {
                huespedId = huespedSeleccionado.Id;
            }
            else
            {
                DialogoMensaje.Informar(this, "Hotelia", "Seleccione un huesped (use la vista Huespedes para registrar uno nuevo).", TipoIcono.Aviso);
                return;
            }

            var habitacion = db.Habitaciones.FirstOrDefault(h => h.Id == habitacionItem.Id);

            if (habitacion == null)
            {
                DialogoMensaje.Informar(this, "Hotelia", "La habitacion seleccionada no existe.", TipoIcono.Aviso);
                return;
            }

            if (habitacion.Estado != EstadoDisponible)
            {
                DialogoMensaje.Informar(this, "Hotelia", "La habitacion ya no esta disponible.", TipoIcono.Aviso);
                return;
            }

            var ahora = DateTime.Now;
            var estancia = new Estancia
            {
                HabitacionId = habitacion.Id,
                HuespedId = huespedId,
                FechaEntrada = ahora,
                FechaSalidaPrevista = ahora.AddDays(noches),
                FechaSalidaReal = null,
                Noches = noches,
                TotalPagado = habitacion.PrecioPorNoche * noches,
                Activa = true
            };

            habitacion.Estado = EstadoOcupada;
            db.Estancias.Add(estancia);
            db.SaveChanges();
            DialogoMensaje.Informar(this, "Hotelia", "Check-In registrado: habitacion " + habitacion.Numero + " por " + noches + " noche(s).", TipoIcono.Informacion);
            LimpiarFormularioCheckIn();
            CargarHuespedesCombo();
            CargarHabitacionesCombo();
            ActualizarTotalCheckIn();
            RefreshEstancias();
        }

        private void LimpiarFormularioCheckIn()
        {
            comboHabitacion.SelectedIndex = -1;
            comboHuesped.SelectedIndex = -1;
            txtNoches.Text = "1";
        }

        private void RefreshEstancias()
        {
            using var db = new HotelDbContext();
            var rows = db.Estancias
                .Where(e => e.Activa)
                .OrderBy(e => e.FechaEntrada)
                .Select(e => new EstanciaRow
                {
                    Id = e.Id,
                    Numero = e.Habitacion.Numero,
                    HuespedNombre = e.Huesped.NombreCompleto,
                    FechaEntradaTexto = e.FechaEntrada.ToString("dd/MM/yyyy"),
                    FechaSalidaTexto = e.FechaSalidaPrevista.ToString("dd/MM/yyyy"),
                    Noches = e.Noches,
                    TotalTexto = "$" + e.TotalPagado.ToString("0.00")
                })
                .ToList();

            gridEstancias.ItemsSource = rows;
        }

        private void BtnCheckOutClick(object sender, RoutedEventArgs e)
        {
            if (sender is not Button boton)
            {
                return;
            }

            var id = boton.Tag as int?;

            if (id == null)
            {
                return;
            }

            using var db = new HotelDbContext();
            var estancia = db.Estancias.Include(x => x.Habitacion).FirstOrDefault(x => x.Id == id.Value);

            if (estancia == null)
            {
                return;
            }

            estancia.FechaSalidaReal = DateTime.Now;
            estancia.Activa = false;
            estancia.Habitacion?.Estado = EstadoLimpieza;
            db.SaveChanges();
            CargarHabitacionesCombo();
            ActualizarTotalCheckIn();
            RefreshEstancias();
        }

        // ---------- Habitaciones ----------
        private void RefreshHabitaciones()
        {
            using var db = new HotelDbContext();
            var rows = db.Habitaciones
                .OrderBy(h => h.Numero)
                .Select(h => new HabitacionRow
                {
                    Id = h.Id,
                    Numero = h.Numero,
                    Tipo = h.Tipo,
                    PrecioTexto = "$" + h.PrecioPorNoche.ToString("0.00"),
                    Estado = h.Estado
                })
                .ToList();

            gridHabitaciones.ItemsSource = rows;
        }

        private void LimpiarFormularioHab()
        {
            habitacionEditandoId = 0;
            habNumero.Text = string.Empty;
            habPrecio.Text = string.Empty;
            habTipo.SelectedIndex = 0;
            habEstado.SelectedIndex = 0;
        }

        private void GridHabitacionesSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (gridHabitaciones.SelectedItem is not HabitacionRow row)
            {
                return;
            }

            habitacionEditandoId = row.Id;
            habNumero.Text = row.Numero;
            habTipo.SelectedItem = row.Tipo;
            habPrecio.Text = row.PrecioTexto.Replace("$", string.Empty).Trim();
            habEstado.SelectedItem = row.Estado;
        }

        private void BtnGuardarHabClick(object sender, RoutedEventArgs e)
        {
            var numero = habNumero.Text.Trim();

            if (string.IsNullOrWhiteSpace(numero))
            {
                DialogoMensaje.Informar(this, "Hotelia", "Indique el numero de la habitacion.", TipoIcono.Aviso);
                return;
            }

            if (!decimal.TryParse(habPrecio.Text, out var precio) || precio < 0)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Indique un precio valido por noche.", TipoIcono.Aviso);
                return;
            }

            var tipo = habTipo.SelectedItem as string ?? TipoSencilla;
            var estado = habEstado.SelectedItem as string ?? EstadoDisponible;
            using var db = new HotelDbContext();

            if (habitacionEditandoId == 0)
            {
                if (db.Habitaciones.Any(h => h.Numero == numero))
                {
                    DialogoMensaje.Informar(this, "Hotelia", "Ya existe una habitacion con ese numero.", TipoIcono.Aviso);
                    return;
                }

                db.Habitaciones.Add(new Habitacion
                {
                    Numero = numero,
                    Tipo = tipo,
                    PrecioPorNoche = precio,
                    Estado = estado
                });
            }
            else
            {
                var habitacion = db.Habitaciones.FirstOrDefault(h => h.Id == habitacionEditandoId);

                if (habitacion == null)
                {
                    return;
                }

                if (db.Habitaciones.Any(h => h.Numero == numero && h.Id != habitacion.Id))
                {
                    DialogoMensaje.Informar(this, "Hotelia", "Ya existe otra habitacion con ese numero.", TipoIcono.Aviso);
                    return;
                }

                habitacion.Numero = numero;
                habitacion.Tipo = tipo;
                habitacion.PrecioPorNoche = precio;
                habitacion.Estado = estado;
            }

            db.SaveChanges();
            LimpiarFormularioHab();
            RefreshHabitaciones();
        }

        private void BtnCancelarHabClick(object sender, RoutedEventArgs e)
        {
            LimpiarFormularioHab();
            gridHabitaciones.SelectedIndex = -1;
        }

        private void BtnEliminarHabClick(object sender, RoutedEventArgs e)
        {
            if (habitacionEditandoId == 0)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Seleccione una habitacion para eliminar.", TipoIcono.Aviso);
                return;
            }

            var respuesta = DialogoMensaje.Confirmar(this, "Hotelia", "Eliminar la habitacion seleccionada? Esta accion no se puede deshacer.");

            if (respuesta != true)
            {
                return;
            }

            using var db = new HotelDbContext();
            var habitacion = db.Habitaciones.FirstOrDefault(h => h.Id == habitacionEditandoId);

            if (habitacion != null)
            {
                var tieneEstancias = db.Estancias.Any(x => x.HabitacionId == habitacion.Id);

                if (tieneEstancias)
                {
                    DialogoMensaje.Informar(this, "Hotelia", "No se puede eliminar porque tiene estancias asociadas.", TipoIcono.Aviso);
                    return;
                }

                db.Habitaciones.Remove(habitacion);
                db.SaveChanges();
            }

            LimpiarFormularioHab();
            RefreshHabitaciones();
        }

        // ---------- Huespedes e Historial ----------
        private void RefreshHuespedes()
        {
            using var db = new HotelDbContext();
            var query = db.Huespedes.AsQueryable();
            var filtro = txtBuscarHuesped.Text.Trim();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                query = query.Where(h => h.NombreCompleto.Contains(filtro) || h.Telefono.Contains(filtro));
            }

            var rows = query
                .OrderBy(h => h.NombreCompleto)
                .Select(h => new HuespedRow
                {
                    Id = h.Id,
                    NombreCompleto = h.NombreCompleto,
                    Telefono = h.Telefono,
                    DocumentoIdentidad = h.DocumentoIdentidad,
                    Notas = h.Notas
                })
                .ToList();

            gridHuespedes.ItemsSource = rows;
        }

        private void TxtBuscarHuespedTextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshHuespedes();
        }

        private void LimpiarFormularioHuesped()
        {
            huespedEditandoId = 0;
            huespedNombre.Text = string.Empty;
            huespedTelefono.Text = string.Empty;
            huespedDocumento.Text = string.Empty;
            huespedNotas.Text = string.Empty;
        }

        private void GridHuespedesSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (gridHuespedes.SelectedItem is not HuespedRow row)
            {
                return;
            }

            huespedEditandoId = row.Id;
            huespedNombre.Text = row.NombreCompleto;
            huespedTelefono.Text = row.Telefono;
            huespedDocumento.Text = row.DocumentoIdentidad;
            huespedNotas.Text = row.Notas;
        }

        private void BtnGuardarHuespedClick(object sender, RoutedEventArgs e)
        {
            var nombre = huespedNombre.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                DialogoMensaje.Informar(this, "Hotelia", "Indique el nombre completo del huesped.", TipoIcono.Aviso);
                return;
            }

            var telefono = huespedTelefono.Text.Trim();
            var documento = huespedDocumento.Text.Trim();
            var notas = huespedNotas.Text.Trim();
            using var db = new HotelDbContext();

            if (huespedEditandoId == 0)
            {
                db.Huespedes.Add(new Huesped
                {
                    NombreCompleto = nombre,
                    Telefono = telefono,
                    DocumentoIdentidad = documento,
                    Notas = notas
                });
            }
            else
            {
                var huesped = db.Huespedes.FirstOrDefault(h => h.Id == huespedEditandoId);

                if (huesped == null)
                {
                    return;
                }

                huesped.NombreCompleto = nombre;
                huesped.Telefono = telefono;
                huesped.DocumentoIdentidad = documento;
                huesped.Notas = notas;
            }

            db.SaveChanges();
            LimpiarFormularioHuesped();
            gridHuespedes.SelectedIndex = -1;
            RefreshHuespedes();
        }

        private void BtnCancelarHuespedClick(object sender, RoutedEventArgs e)
        {
            LimpiarFormularioHuesped();
            gridHuespedes.SelectedIndex = -1;
        }

        private void BtnEliminarHuespedClick(object sender, RoutedEventArgs e)
        {
            if (huespedEditandoId == 0)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Seleccione un huesped para eliminar.", TipoIcono.Aviso);
                return;
            }

            var respuesta = DialogoMensaje.Confirmar(this, "Hotelia", "Eliminar el huesped seleccionado? Esta accion no se puede deshacer.");

            if (respuesta != true)
            {
                return;
            }

            using var db = new HotelDbContext();
            var huesped = db.Huespedes.FirstOrDefault(h => h.Id == huespedEditandoId);

            if (huesped != null)
            {
                var tieneEstancias = db.Estancias.Any(x => x.HuespedId == huesped.Id);

                if (tieneEstancias)
                {
                    DialogoMensaje.Informar(this, "Hotelia", "No se puede eliminar porque tiene estancias asociadas.", TipoIcono.Aviso);
                    return;
                }

                db.Huespedes.Remove(huesped);
                db.SaveChanges();
            }

            LimpiarFormularioHuesped();
            gridHuespedes.SelectedIndex = -1;
            RefreshHuespedes();
        }

        private void RefreshHistorial()
        {
            using var db = new HotelDbContext();
            var rows = db.Estancias
                .Where(e => !e.Activa)
                .OrderByDescending(e => e.FechaSalidaReal)
                .Select(e => new HistorialRow
                {
                    Id = e.Id,
                    Numero = e.Habitacion.Numero,
                    HuespedNombre = e.Huesped.NombreCompleto,
                    FechaEntradaTexto = e.FechaEntrada.ToString("dd/MM/yyyy"),
                    FechaSalidaTexto = (e.FechaSalidaReal ?? e.FechaSalidaPrevista).ToString("dd/MM/yyyy"),
                    Noches = e.Noches,
                    TotalTexto = "$" + e.TotalPagado.ToString("0.00")
                })
                .ToList();

            gridHistorial.ItemsSource = rows;
        }
    }
}
