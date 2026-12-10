using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Hotelia.Views
{
    public partial class DialogoMensaje : Window
    {
        private ResultadoDialogo resultado = ResultadoDialogo.Aceptar;

        public DialogoMensaje()
        {
            InitializeComponent();
        }

        public static bool? Confirmar(Window owner, string titulo, string mensaje)
        {
            var dialogo = new DialogoMensaje
            {
                Owner = owner
            };

            dialogo.Preparar(titulo, mensaje, TipoIcono.Pregunta);
            dialogo.MostrarBotonSiNo();

            var mostrado = dialogo.ShowDialog();

            if (mostrado == null)
            {
                return null;
            }

            return dialogo.resultado == ResultadoDialogo.Si;
        }

        public static void Informar(Window owner, string titulo, string mensaje, TipoIcono tipo)
        {
            var dialogo = new DialogoMensaje
            {
                Owner = owner
            };

            dialogo.Preparar(titulo, mensaje, tipo);
            dialogo.MostrarBotonAceptar();
            dialogo.ShowDialog();
        }

        private void Preparar(string titulo, string mensaje, TipoIcono tipo)
        {
            lblTitulo.Text = titulo;
            lblMensaje.Text = mensaje;

            var (color, simbolo) = EstiloParaTipo(tipo);
            bdIcono.Background = color;
            txtIcono.Text = simbolo;
        }

        private void MostrarBotonAceptar()
        {
            var boton = new Button
            {
                Style = (Style)FindResource("PrimaryButton"),
                Content = "Aceptar",
                MinWidth = 110
            };

            boton.Click += BtnAceptarClick;
            panelBotones.Children.Add(boton);
        }

        private void MostrarBotonSiNo()
        {
            var botonNo = new Button
            {
                Style = (Style)FindResource("SecondaryButton"),
                Content = "No",
                MinWidth = 90,
                Margin = new Thickness(0, 0, 10, 0)
            };

            botonNo.Click += BtnNoClick;

            var botonSi = new Button
            {
                Style = (Style)FindResource("PrimaryButton"),
                Content = "Si",
                MinWidth = 90
            };

            botonSi.Click += BtnSiClick;
            panelBotones.Children.Add(botonNo);
            panelBotones.Children.Add(botonSi);
        }

        private void BtnAceptarClick(object sender, RoutedEventArgs e)
        {
            resultado = ResultadoDialogo.Aceptar;
            Close();
        }

        private void BtnSiClick(object sender, RoutedEventArgs e)
        {
            resultado = ResultadoDialogo.Si;
            Close();
        }

        private void BtnNoClick(object sender, RoutedEventArgs e)
        {
            resultado = ResultadoDialogo.No;
            Close();
        }

        private static readonly Brush colorAviso = CrearBrush(0xF5, 0x9E, 0x0B);

        private static readonly Brush colorInfo = CrearBrush(0x3B, 0x82, 0xF6);

        private static Brush CrearBrush(byte rojo, byte verde, byte azul)
        {
            var brush = new SolidColorBrush(Color.FromRgb(rojo, verde, azul));
            brush.Freeze();
            return brush;
        }

        private (Brush, string) EstiloParaTipo(TipoIcono tipo)
        {
            if (tipo == TipoIcono.Aviso)
            {
                return (colorAviso, "!");
            }

            if (tipo == TipoIcono.Pregunta)
            {
                return (colorInfo, "?");
            }

            return (colorInfo, "i");
        }
    }
}
