using ShablonMaui.Models;
using System.Collections.ObjectModel;

namespace ShablonMaui.PageModels;

public class ShablonPageModel
{
    public ObservableCollection<ShablonItem> Shablons { get; } = new()
    {
        new ShablonItem { Name = "Alice", Age = 30 },
        new ShablonItem { Name = "Bob",   Age = 25 },
        new ShablonItem { Name = "Carol", Age = 41 }
    };
    public ObservableCollection<ShablonItem> Shablons1 { get; } = new()
    {
        new ShablonItem { Name = "Sunday", Age = 30 },
        new ShablonItem { Name = "Monday",   Age = 25 },
        new ShablonItem { Name = "Thuthday", Age = 41 }
    };
}
