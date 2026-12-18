using System;
using System.Globalization;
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
        private readonly Brush colorDisponible = CrearBrush(0x10, 0xB9, 0x81);
        private readonly Brush colorOcupada = CrearBrush(0x3B, 0x82, 0xF6);
        private readonly Brush colorLimpieza = CrearBrush(0xF5, 0x9E, 0x0B);
        private readonly Brush colorReservada = CrearBrush(0x8B, 0x5C, 0xF6);
        private readonly Brush colorInactiva = CrearBrush(0x9C, 0xA3, 0xAF);

        private static Brush CrearBrush(byte rojo, byte verde, byte azul)
        {
            var brush = new SolidColorBrush(Color.FromRgb(rojo, verde, azul));
            brush.Freeze();
            return brush;
        }

        private int habitacionEditandoId = 0;
        private int huespedEditandoId = 0;

        public MainWindow()
        {
            InitializeComponent();

            using (var db = new HotelDbContext())
            {
                db.Inicializar();
            }

            habTipo.ItemsSource = new[] { Constants.TipoSencilla, Constants.TipoDoble, Constants.TipoSuite };
            habTipo.SelectedIndex = 0;
            habEstado.ItemsSource = new[] { Constants.EstadoDisponible, Constants.EstadoOcupada, Constants.EstadoLimpieza, Constants.EstadoReservada };
            habEstado.SelectedIndex = 0;

            comboHabitacion.SelectionChanged += ComboHabitacionSelectionChanged;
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
            reservasView.Visibility = Visibility.Collapsed;
            huespedesView.Visibility = Visibility.Collapsed;
            RefreshTablero();
        }

        private void MostrarVistaCheckIn()
        {
            ActivarNav(navCheckIn);
            tableroView.Visibility = Visibility.Collapsed;
            checkInView.Visibility = Visibility.Visible;
            habitacionesView.Visibility = Visibility.Collapsed;
            reservasView.Visibility = Visibility.Collapsed;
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
            reservasView.Visibility = Visibility.Collapsed;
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
            reservasView.Visibility = Visibility.Collapsed;
            huespedesView.Visibility = Visibility.Visible;
            LimpiarFormularioHuesped();
            RefreshHuespedes();
            RefreshHistorial();
        }

        private void ActivarNav(Button activo)
        {
            var botones = new[] { navTablero, navCheckIn, navHabitaciones, navHuespedes, navReservas };
            var estiloActivo = (Style)FindResource("NavButtonActive");
            var estiloNormal = (Style)FindResource("NavButton");

            foreach (var boton in botones)
            {
                boton.Style = (boton == activo) ? estiloActivo : estiloNormal;
            }
        }

        private void MostrarVistaReservas()
        {
            ActivarNav(navReservas);
            tableroView.Visibility = Visibility.Collapsed;
            checkInView.Visibility = Visibility.Collapsed;
            habitacionesView.Visibility = Visibility.Collapsed;
            huespedesView.Visibility = Visibility.Collapsed;
            reservasView.Visibility = Visibility.Visible;
            CargarReservasCombos();
            RefreshReservas();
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

        private void NavReservasClick(object sender, RoutedEventArgs e)
        {
            MostrarVistaReservas();
        }

        private void ComboHabitacionSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ActualizarTotalCheckIn();
        }

        private void ComboHuespedSeleccionado(ComboHuespedItem item)
        {
            ActualizarTotalCheckIn();
        }

        private void TxtNochesTextChanged(object sender, TextChangedEventArgs e)
        {
            ActualizarTotalCheckIn();
        }

        // ---------- Utilidades ----------
        private int? LeerNoches()
        {
            if (int.TryParse(txtNoches.Text, out var noches) && noches >= 1)
            {
                return noches;
            }

            return null;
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

            var noches = LeerNoches() ?? 1;
            lblTotal.Text = "$" + (precio * noches).ToString("0.00");
        }

        private Brush ColorParaEstado(string estado)
        {
            if (estado == Constants.EstadoDisponible)
            {
                return colorDisponible;
            }

            if (estado == Constants.EstadoOcupada)
            {
                return colorOcupada;
            }

            if (estado == Constants.EstadoLimpieza)
            {
                return colorLimpieza;
            }

            if (estado == Constants.EstadoReservada)
            {
                return colorReservada;
            }

            return colorInactiva;
        }

        private void CrearHuespedDesdeDialogo(out int id)
        {
            id = 0;
            var dialogo = DialogoEntrada.Mostrar(this, "Nuevo huesped");

            if (dialogo == null)
            {
                return;
            }

            using var db = new HotelDbContext();
            var huesped = new Huesped
            {
                NombreCompleto = dialogo.Nombre,
                Telefono = dialogo.Telefono,
                DocumentoIdentidad = dialogo.Documento,
                Notas = dialogo.Notas,
                Activo = true
            };

            db.Huespedes.Add(huesped);
            db.SaveChanges();
            id = huesped.Id;
        }

        // ---------- Tablero ----------
        private void RefreshTablero()
        {
            using var db = new HotelDbContext();
            var habitaciones = db.Habitaciones.OrderBy(h => h.Numero).ToList();
            var estancias = db.Estancias.Include(e => e.Huesped).ToList();
            var disponibles = habitaciones.Count(h => h.Estado == Constants.EstadoDisponible);
            var ocupadas = habitaciones.Count(h => h.Estado == Constants.EstadoOcupada);
            var limpieza = habitaciones.Count(h => h.Estado == Constants.EstadoLimpieza);
            var hoy = DateTime.Today;
            var ingresos = estancias
                .Where(e => e.FechaSalidaReal.HasValue && e.FechaSalidaReal.Value.Date == hoy)
                .Sum(e => e.TotalPagado);

            counterDisponibles.Text = disponibles.ToString();
            counterOcupadas.Text = ocupadas.ToString();
            counterLimpieza.Text = limpieza.ToString();
            var reservadas = habitaciones.Count(h => h.Estado == Constants.EstadoReservada);
            counterReservadas.Text = reservadas.ToString();
            counterIngresos.Text = "$" + ingresos.ToString("0.00");

            var cards = habitaciones.Select(h => new HabitacionCard
            {
                Id = h.Id,
                Numero = h.Numero,
                Tipo = h.Tipo,
                Estado = h.Estado,
                PrecioTexto = "$" + h.PrecioPorNoche.ToString("0.00") + " / noche",
                EstadoColor = ColorParaEstado(h.Estado),
                EsLimpieza = h.Estado == Constants.EstadoLimpieza,
                HuespedNombre = estancias
                    .Where(e => e.Activa && e.HabitacionId == h.Id)
                    .Select(e => e.Huesped.NombreCompleto)
                    .FirstOrDefault() ?? string.Empty,
                SalidaTexto = estancias
                    .Where(e => e.Activa && e.HabitacionId == h.Id)
                    .Select(e => e.FechaSalidaPrevista.ToString("dd/MM/yyyy"))
                    .FirstOrDefault() ?? string.Empty
            }).ToList();

            tableroItems.ItemsSource = cards;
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
                habitacion.Estado = Constants.EstadoDisponible;
                db.SaveChanges();
            }

            RefreshTablero();
        }

        // ---------- Check-In / Check-Out ----------
        private void SeleccionarHuespedPorId(ComboHuespedEditor editor, int id)
        {
            var item = editor.TodosLosHuespedes.FirstOrDefault(h => h.Id == id);

            if (item != null)
            {
                editor.HuespedSeleccionadoItem = item;
            }
        }

        private void CargarHuespedesCombo()
        {
            using var db = new HotelDbContext();
            var items = db.Huespedes
                .Where(h => h.Activo)
                .OrderBy(h => h.NombreCompleto)
                .Select(h => new ComboHuespedItem { Id = h.Id, Display = h.NombreCompleto })
                .ToList();

            comboHuesped.TodosLosHuespedes = items;
        }

        private void CargarHabitacionesCombo()
        {
            using var db = new HotelDbContext();
            var items = db.Habitaciones
                .Where(h => h.Estado == Constants.EstadoDisponible)
                .OrderBy(h => h.Numero)
                .Select(h => new ComboHabItem { Id = h.Id, Display = h.Numero + " - " + h.Tipo + " ($" + h.PrecioPorNoche.ToString("0.00") + ")" })
                .ToList();

            comboHabitacion.ItemsSource = items;
            comboHabitacion.SelectedIndex = -1;
        }

        private void BtnNuevoHuespedCheckInClick()
        {
            CrearHuespedDesdeDialogo(out var id);

            if (id != 0)
            {
                CargarHuespedesCombo();
                SeleccionarHuespedPorId(comboHuesped, id);
            }
        }

        private void BtnNuevoHuespedReservaClick()
        {
            CrearHuespedDesdeDialogo(out var id);

            if (id != 0)
            {
                CargarReservasCombos();
                SeleccionarHuespedPorId(comboReservaHuesped, id);
            }
        }

        private void BtnCheckInClick(object sender, RoutedEventArgs e)
        {
            if (comboHabitacion.SelectedItem is not ComboHabItem habitacionItem)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Seleccione una habitacion disponible.", TipoIcono.Aviso);
                return;
            }

            var noches = LeerNoches();

            if (noches == null)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Indique un numero de noches valido (1 o mas).", TipoIcono.Aviso);
                return;
            }

            var huesped = comboHuesped.HuespedSeleccionadoItem;

            if (huesped == null)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Seleccione un huesped o cree uno nuevo.", TipoIcono.Aviso);
                return;
            }

            using var db = new HotelDbContext();
            var habitacion = db.Habitaciones.FirstOrDefault(h => h.Id == habitacionItem.Id);

            if (habitacion == null)
            {
                DialogoMensaje.Informar(this, "Hotelia", "La habitacion seleccionada no existe.", TipoIcono.Aviso);
                return;
            }

            if (habitacion.Estado != Constants.EstadoDisponible)
            {
                DialogoMensaje.Informar(this, "Hotelia", "La habitacion ya no esta disponible.", TipoIcono.Aviso);
                return;
            }

            var ahora = DateTime.Now;
            var estancia = new Estancia
            {
                HabitacionId = habitacion.Id,
                HuespedId = huesped.Id,
                FechaEntrada = ahora,
                FechaSalidaPrevista = ahora.AddDays(noches.Value),
                FechaSalidaReal = null,
                Noches = noches.Value,
                TotalPagado = habitacion.PrecioPorNoche * noches.Value,
                Activa = true
            };

            habitacion.Estado = Constants.EstadoOcupada;
            db.Estancias.Add(estancia);
            db.SaveChanges();
            DialogoMensaje.Informar(this, "Hotelia", "Check-In registrado: habitacion " + habitacion.Numero + " por " + noches.Value + " noche(s).", TipoIcono.Informacion);
            LimpiarFormularioCheckIn();
            CargarHuespedesCombo();
            CargarHabitacionesCombo();
            ActualizarTotalCheckIn();
            RefreshEstancias();
        }

        private void LimpiarFormularioCheckIn()
        {
            comboHabitacion.SelectedIndex = -1;
            comboHuesped.HuespedSeleccionadoItem = null;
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
                    TotalTexto = "$" + e.TotalPagado.ToString("0.00"),
                    Vencida = e.FechaSalidaPrevista < DateTime.Today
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

            var ahora = DateTime.Now;
            var nochesExtras = 0;

            if (estancia.FechaSalidaPrevista.Date < ahora.Date)
            {
                nochesExtras = (int)(ahora.Date - estancia.FechaSalidaPrevista.Date).Days;
            }

            if (nochesExtras > 0)
            {
                var precio = estancia.Habitacion != null ? estancia.Habitacion.PrecioPorNoche : 0m;
                var recargo = precio * nochesExtras;
                var respuesta = DialogoMensaje.Confirmar(this, "Hotelia", "La estancia supero la fecha prevista en " + nochesExtras + " noche(s). Se agregara un cargo de $" + recargo.ToString("0.00") + ". Desea aplicarlo?");
                if (respuesta == true)
                {
                    estancia.TotalPagado += recargo;
                }
            }

            estancia.FechaSalidaReal = ahora;
            estancia.Activa = false;
            estancia.Habitacion?.Estado = Constants.EstadoLimpieza;
            db.SaveChanges();
            CargarHabitacionesCombo();
            ActualizarTotalCheckIn();
            RefreshEstancias();
        }

        // ---------- Reservas ----------
        private void CargarReservasCombos()
        {
            using var db = new HotelDbContext();
            var habItems = db.Habitaciones
                .Where(h => h.Estado == Constants.EstadoDisponible || h.Estado == Constants.EstadoReservada)
                .OrderBy(h => h.Numero)
                .Select(h => new ComboHabItem { Id = h.Id, Display = h.Numero + " - " + h.Tipo + " ($" + h.PrecioPorNoche.ToString("0.00") + ")" })
                .ToList();
            comboReservaHabitacion.ItemsSource = habItems;
            comboReservaHabitacion.SelectedIndex = -1;

            var huespedItems = db.Huespedes
                .Where(h => h.Activo)
                .OrderBy(h => h.NombreCompleto)
                .Select(h => new ComboHuespedItem { Id = h.Id, Display = h.NombreCompleto })
                .ToList();
            comboReservaHuesped.TodosLosHuespedes = huespedItems;
        }

        private void RefreshReservas()
        {
            using var db = new HotelDbContext();
            var rows = db.Reservas
                .OrderBy(r => r.FechaEntrada)
                .Select(r => new ReservaRow
                {
                    Id = r.Id,
                    Numero = r.Habitacion.Numero,
                    HuespedNombre = r.Huesped.NombreCompleto,
                    FechaEntradaTexto = r.FechaEntrada.ToString("dd/MM/yyyy"),
                    Noches = r.Noches,
                    TotalTexto = "$" + r.TotalReservado.ToString("0.00")
                })
                .ToList();
            gridReservas.ItemsSource = rows;
        }

        private void BtnGuardarReservaClick(object sender, RoutedEventArgs e)
        {
            if (comboReservaHabitacion.SelectedItem is not ComboHabItem habitacionItem)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Seleccione una habitacion para reservar.", TipoIcono.Aviso);
                return;
            }

            var huesped = comboReservaHuesped.HuespedSeleccionadoItem;

            if (huesped == null)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Seleccione un huesped para la reserva.", TipoIcono.Aviso);
                return;
            }

            if (!DateTime.TryParseExact(fechaReserva.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaEntrada))
            {
                DialogoMensaje.Informar(this, "Hotelia", "Indique una fecha de entrada valida (dd/mm/aaaa).", TipoIcono.Aviso);
                return;
            }

            if (!int.TryParse(txtReservaNoches.Text, out var noches) || noches < 1)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Indique un numero de noches valido (1 o mas).", TipoIcono.Aviso);
                return;
            }

            using var db = new HotelDbContext();
            var habitacion = db.Habitaciones.FirstOrDefault(h => h.Id == habitacionItem.Id);
            if (habitacion == null)
            {
                DialogoMensaje.Informar(this, "Hotelia", "La habitacion seleccionada no existe.", TipoIcono.Aviso);
                return;
            }
            if (habitacion.Estado != Constants.EstadoDisponible && habitacion.Estado != Constants.EstadoReservada)
            {
                DialogoMensaje.Informar(this, "Hotelia", "La habitacion seleccionada no esta disponible para reservar.", TipoIcono.Aviso);
                return;
            }
            var total = habitacion.PrecioPorNoche * noches;
            db.Reservas.Add(new Reserva
            {
                HabitacionId = habitacion.Id,
                HuespedId = huesped.Id,
                FechaEntrada = fechaEntrada,
                Noches = noches,
                TotalReservado = total
            });
            habitacion.Estado = Constants.EstadoReservada;
            db.SaveChanges();
            DialogoMensaje.Informar(this, "Hotelia", "Reserva registrada: habitacion " + habitacion.Numero + " por " + noches + " noche(s).", TipoIcono.Informacion);
            LimpiarFormularioReserva();
            CargarReservasCombos();
            RefreshReservas();
        }

        private void LimpiarFormularioReserva()
        {
            comboReservaHabitacion.SelectedIndex = -1;
            comboReservaHuesped.HuespedSeleccionadoItem = null;
            fechaReserva.Text = DateTime.Today.ToString("dd/MM/yyyy");
            txtReservaNoches.Text = "1";
        }

        private void BtnCancelarReservaClick(object sender, RoutedEventArgs e)
        {
            if (gridReservas.SelectedItem is not ReservaRow row)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Seleccione una reserva para cancelar.", TipoIcono.Aviso);
                return;
            }

            var respuesta = DialogoMensaje.Confirmar(this, "Hotelia", "Cancelar la reserva seleccionada? La habitacion quedara disponible.");
            if (respuesta != true)
            {
                return;
            }

            using var db = new HotelDbContext();
            var reserva = db.Reservas.FirstOrDefault(r => r.Id == row.Id);
            if (reserva != null)
            {
                var habitacion = db.Habitaciones.FirstOrDefault(h => h.Id == reserva.HabitacionId);
                db.Reservas.Remove(reserva);
                if (habitacion != null && habitacion.Estado == Constants.EstadoReservada)
                {
                    habitacion.Estado = Constants.EstadoDisponible;
                }
                db.SaveChanges();
            }
            RefreshReservas();
            CargarReservasCombos();
        }

        private void BtnConfirmarReservaClick(object sender, RoutedEventArgs e)
        {
            if (gridReservas.SelectedItem is not ReservaRow row)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Seleccione una reserva para confirmar.", TipoIcono.Aviso);
                return;
            }

            using var db = new HotelDbContext();
            var reserva = db.Reservas.FirstOrDefault(r => r.Id == row.Id);
            if (reserva == null)
            {
                return;
            }
            var habitacion = db.Habitaciones.FirstOrDefault(h => h.Id == reserva.HabitacionId);
            if (habitacion == null || habitacion.Estado != Constants.EstadoReservada)
            {
                DialogoMensaje.Informar(this, "Hotelia", "La habitacion de la reserva ya no esta reservada.", TipoIcono.Aviso);
                return;
            }
            var ahora = DateTime.Now;
            var estancia = new Estancia
            {
                HabitacionId = habitacion.Id,
                HuespedId = reserva.HuespedId,
                FechaEntrada = ahora,
                FechaSalidaPrevista = ahora.AddDays(reserva.Noches),
                FechaSalidaReal = null,
                Noches = reserva.Noches,
                TotalPagado = reserva.TotalReservado,
                Activa = true
            };
            habitacion.Estado = Constants.EstadoOcupada;
            db.Estancias.Add(estancia);
            db.Reservas.Remove(reserva);
            db.SaveChanges();
            DialogoMensaje.Informar(this, "Hotelia", "Reserva confirmada: habitacion " + habitacion.Numero + " en check-in.", TipoIcono.Informacion);
            CargarReservasCombos();
            RefreshReservas();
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

            var tipo = habTipo.SelectedItem as string ?? Constants.TipoSencilla;
            var estado = habEstado.SelectedItem as string ?? Constants.EstadoDisponible;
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
                query = query.Where(h => h.NombreCompleto.Contains(filtro) || (h.Telefono ?? string.Empty).Contains(filtro));
            }

            var rows = query
                .OrderBy(h => h.NombreCompleto)
                .Select(h => new HuespedRow
                {
                    Id = h.Id,
                    NombreCompleto = h.NombreCompleto,
                    Telefono = h.Telefono,
                    DocumentoIdentidad = h.DocumentoIdentidad,
                    Notas = h.Notas,
                    EstadoTexto = h.Activo ? "Activo" : "Inactivo"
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
            chkHuespedActivo.IsChecked = true;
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
            chkHuespedActivo.IsChecked = row.EstadoTexto == "Activo";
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
            var activo = chkHuespedActivo.IsChecked == true;
            using var db = new HotelDbContext();

            if (huespedEditandoId == 0)
            {
                db.Huespedes.Add(new Huesped
                {
                    NombreCompleto = nombre,
                    Telefono = telefono,
                    DocumentoIdentidad = documento,
                    Notas = notas,
                    Activo = activo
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
                huesped.Activo = activo;
            }

            db.SaveChanges();
            LimpiarFormularioHuesped();
            gridHuespedes.SelectedIndex = -1;
            RefreshHuespedes();
        }

        private void BtnNuevoHuespedClick(object sender, RoutedEventArgs e)
        {
            CrearHuespedDesdeDialogo(out var id);

            if (id == 0)
            {
                return;
            }

            LimpiarFormularioHuesped();
            RefreshHuespedes();

            var filas = gridHuespedes.ItemsSource as System.Collections.IList;

            if (filas != null)
            {
                foreach (var f in filas)
                {
                    if (f is HuespedRow fila && fila.Id == id)
                    {
                        gridHuespedes.SelectedItem = fila;
                        break;
                    }
                }
            }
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
                    DialogoMensaje.Informar(this, "Hotelia", "No se puede eliminar porque tiene estancias asociadas. Marque el huesped como inactivo si no quiere usarlo mas.", TipoIcono.Aviso);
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
