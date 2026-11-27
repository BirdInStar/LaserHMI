using MaterialDesignThemes.Wpf;

namespace LaserHMI.Models
{
    public class MenuItemModel
    {
        public string Title { get; set; }
        public PackIconKind Icon { get; set; }

        public MenuItemModel(string title, PackIconKind icon)
        {
            Title = title;
            Icon = icon;
        }
    }
}
