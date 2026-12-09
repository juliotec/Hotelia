namespace Hotelia.ViewModels
{
    public class ComboHabItem
    {
        public int Id { get; set; }

        public string Display { get; set; } = string.Empty;

        public override string ToString()
        {
            return Display;
        }
    }
}
