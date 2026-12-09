namespace Hotelia.ViewModels
{
    public class ComboHuespedItem
    {
        public int Id { get; set; }

        public string Display { get; set; } = string.Empty;

        public override string ToString()
        {
            return Display;
        }
    }
}
