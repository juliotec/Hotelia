using System.ComponentModel;

namespace Hotelia.ViewModels
{
    public class ComboHuespedItem : INotifyPropertyChanged
    {
        private string display = string.Empty;

        public int Id { get; set; }

        public string Display
        {
            get
            {
                return display;
            }

            set
            {
                display = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Display)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ToString)));
            }
        }

        public override string ToString()
        {
            return Display;
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
