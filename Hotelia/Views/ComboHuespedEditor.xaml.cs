using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Hotelia.ViewModels;

namespace Hotelia.Views
{
    public partial class ComboHuespedEditor : UserControl
    {
        private bool aplicandoFiltro = false;

        private List<ComboHuespedItem> todosLosHuespedes = new List<ComboHuespedItem>();

        public ComboHuespedEditor()
        {
            InitializeComponent();
            combo.SelectionChanged += ComboSelectionChanged;
            combo.DropDownOpened += ComboDropDownOpened;
        }

        public event Action<ComboHuespedItem> HuespedSeleccionado;

        public event Action NuevoHuespedSolicitado;

        public List<ComboHuespedItem> TodosLosHuespedes
        {
            get
            {
                return todosLosHuespedes;
            }

            set
            {
                var idSeleccionado = (combo.SelectedItem as ComboHuespedItem)?.Id ?? -1;

                todosLosHuespedes = value ?? new List<ComboHuespedItem>();
                AplicarFiltro();

                if (idSeleccionado != -1)
                {
                    combo.SelectedItem = todosLosHuespedes.FirstOrDefault(h => h.Id == idSeleccionado);
                }
            }
        }

        public ComboHuespedItem HuespedSeleccionadoItem
        {
            get
            {
                return combo.SelectedItem as ComboHuespedItem;
            }

            set
            {
                if (value == null)
                {
                    combo.SelectedItem = null;
                    return;
                }

                var item = todosLosHuespedes.FirstOrDefault(h => h.Id == value.Id);

                if (item != null)
                {
                    combo.SelectedItem = item;
                }
            }
        }

        public bool MostrarBotonNuevo
        {
            get
            {
                return (bool)GetValue(MostrarBotonNuevoProperty);
            }

            set
            {
                SetValue(MostrarBotonNuevoProperty, value);
            }
        }

        public static readonly DependencyProperty MostrarBotonNuevoProperty =
            DependencyProperty.Register(nameof(MostrarBotonNuevo), typeof(bool), typeof(ComboHuespedEditor), new PropertyMetadata(true, OnMostrarBotonNuevoChanged));

        public string Busqueda
        {
            get
            {
                return (string)GetValue(BusquedaProperty);
            }

            set
            {
                SetValue(BusquedaProperty, value);
            }
        }

        public static readonly DependencyProperty BusquedaProperty =
            DependencyProperty.Register(nameof(Busqueda), typeof(string), typeof(ComboHuespedEditor), new PropertyMetadata(string.Empty, OnBusquedaChanged));

        private static void OnMostrarBotonNuevoChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (ComboHuespedEditor)d;
            control.btnNuevo.Visibility = (bool)e.NewValue ? Visibility.Visible : Visibility.Collapsed;
        }

        private static void OnBusquedaChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (ComboHuespedEditor)d;
            control.AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            if (aplicandoFiltro)
            {
                return;
            }

            aplicandoFiltro = true;
            var idSeleccionado = (combo.SelectedItem as ComboHuespedItem)?.Id ?? -1;
            var texto = Busqueda?.Trim() ?? string.Empty;
            var filtrados = string.IsNullOrEmpty(texto)
                ? todosLosHuespedes
                : todosLosHuespedes.Where(h => h.Display.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            combo.ItemsSource = filtrados;

            if (idSeleccionado != -1)
            {
                combo.SelectedItem = filtrados.FirstOrDefault(h => h.Id == idSeleccionado);
            }

            aplicandoFiltro = false;
        }

        private void ComboSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            HuespedSeleccionado?.Invoke(combo.SelectedItem as ComboHuespedItem);
        }

        private void ComboDropDownOpened(object sender, EventArgs e)
        {
            var txtBusqueda = combo.Template?.FindName("txtBusqueda", combo) as TextBox;
            txtBusqueda?.Focus();

            Busqueda = string.Empty;
        }

        private void BtnNuevoClick(object sender, RoutedEventArgs e)
        {
            NuevoHuespedSolicitado?.Invoke();
        }
    }
}
