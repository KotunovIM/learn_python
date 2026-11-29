using System.Collections.ObjectModel;

namespace CheckApps.Models;

public class ArchiveRow
{
    public string Name { get; set; } = "";
    public Color AccentColor { get; set; } = Colors.Black;
    public ObservableCollection<ArchiveItem> Items { get; } = new();
}
