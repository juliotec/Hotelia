using System.Windows;

namespace Hotelia.Views
{
    public partial class DialogoEntrada : Window
    {
        public string Nombre { get; private set; } = string.Empty;

        public string Telefono { get; private set; } = string.Empty;

        public string Documento { get; private set; } = string.Empty;

        public string Notas { get; private set; } = string.Empty;

        public DialogoEntrada()
        {
            InitializeComponent();
        }

        public static DialogoEntrada Mostrar(Window owner, string titulo)
        {
            var dialogo = new DialogoEntrada
            {
                Owner = owner
            };

            dialogo.lblTitulo.Text = titulo;
            dialogo.txtNombre.Focus();

            if (dialogo.ShowDialog() != true)
            {
                return null;
            }

            return dialogo;
        }

        private void BtnAceptarClick(object sender, RoutedEventArgs e)
        {
            Nombre = txtNombre.Text.Trim();

            if (Nombre.Length == 0)
            {
                DialogoMensaje.Informar(this, "Hotelia", "Indique el nombre completo del huesped.", TipoIcono.Aviso);
                return;
            }

            Telefono = txtTelefono.Text.Trim();
            Documento = txtDocumento.Text.Trim();
            Notas = txtNotas.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void BtnCancelarClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
