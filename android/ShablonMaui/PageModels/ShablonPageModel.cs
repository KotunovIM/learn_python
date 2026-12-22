using ShablonMaui.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ShablonMaui.PageModels;

public class ShablonPageModel
{
    public ObservableCollection<ShablonItem> Shablons { get; } = new()
    {
        new ShablonItem { Name = "Alice", Age = 30 },
        new ShablonItem { Name = "Bob",   Age = 25 },
        new ShablonItem { Name = "Carol", Age = 41 }
    };
    public ObservableCollection<ShablonActionItem> ShablonActionItem { get; } = new()
    {
        new ShablonActionItem { ActionName = "Закрыть окно на кухне", Id = 30 },
        new ShablonActionItem { ActionName = "Закрыть краны",   Id = 25 },
        new ShablonActionItem { ActionName = "Выключить свет", Id = 41 },
        new ShablonActionItem { ActionName = "Выключить газ", Id = 1 },
        new ShablonActionItem { ActionName = "Перекрыть воду", Id = 2 },
        new ShablonActionItem { ActionName = "Проверить дверцу холодильника", Id = 41 },
        new ShablonActionItem { ActionName = "Проверить дверь", Id = 41 }
    };

    public ObservableCollection<ShablonArchive> ShablonsArchive { get; } = new()
    {
        new ShablonArchive { ActionName = "Закрыть окно на кухне", SelectedAt = DateTime.Now },
        new ShablonArchive { ActionName = "Закрыть краны",   SelectedAt = DateTime.Now },
        new ShablonArchive { ActionName = "Выключить свет", SelectedAt = DateTime.Now },
        new ShablonArchive { ActionName = "Выключить газ", SelectedAt = DateTime.Now },
        new ShablonArchive { ActionName = "Перекрыть воду", SelectedAt = DateTime.Now },
        new ShablonArchive { ActionName = "Проверить дверцу холодильника", SelectedAt = DateTime.Now },
        new ShablonArchive { ActionName = "Проверить дверь", SelectedAt = DateTime.Now }
    };
    public ICommand AddCommand { get; }

    public ShablonPageModel()
    {
        AddCommand = new Command(async () => await Shell.Current.GoToAsync("add"));
    }
}
