using ShablonMaui.Config;
using ShablonMaui.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ShablonMaui.PageModels;

public class ShablonPageModel
{
    public ObservableCollection<ShablonItem> Shablons { get; } = AppConfig.TestShablons;
    public ObservableCollection<ShablonItem> Shablons1 { get; } = new()
    {
        new ShablonItem { Name = "+ Добавить", Age = 30 },
        new ShablonItem { Name = "Alice", Age = 30 },
        new ShablonItem { Name = "Bob",   Age = 25 },
        new ShablonItem { Name = "Carol", Age = 41 }
    };

    public ObservableCollection<ShablonActionItem> ShablonActionItem { get; } = AppConfig.TestShablonActionItem;
    public ObservableCollection<ShablonActionItem> ShablonActionItem1 { get; } = new()
    {
        new ShablonActionItem { ActionName = "+ Добавить", Id = 30 },
        new ShablonActionItem { ActionName = "Закрыть окно на кухне", Id = 30 },
        new ShablonActionItem { ActionName = "Закрыть краны",   Id = 25 },
        new ShablonActionItem { ActionName = "Выключить свет", Id = 41 },
        new ShablonActionItem { ActionName = "Выключить газ", Id = 1 },
        new ShablonActionItem { ActionName = "Перекрыть воду", Id = 2 },
        new ShablonActionItem { ActionName = "Проверить дверцу холодильника", Id = 41 },
        new ShablonActionItem { ActionName = "Проверить дверь", Id = 41 }
    };

    public ObservableCollection<ShablonArchive> ShablonsArchive { get; } = AppConfig.TestShablonArhive;//GetShablons(); //CreateShablons();
    private static readonly Dictionary<string, DateTime> Source = new()
           {
            { "Закрыть окно на кухне",          DateTime.Now },
            { "Закрыть краны",                  DateTime.Now },
            { "Закрыть окно на кухне",          DateTime.Now },
            { "Закрыть краны",                  DateTime.Now },
            { "Выключить свет",                 DateTime.Now },
            { "Выключить газ",                  DateTime.Now },
            { "Перекрыть воду",                 DateTime.Now },
            { "Проверить дверцу холодильника",  DateTime.Now },
            { "Проверить дверь",                DateTime.Now }
        };

   // public ObservableCollection<ShablonArchive> ShablonArchive { get; } = //GetShablons(); //CreateShablons();
    // ← сюда
    private static ObservableCollection<ShablonArchive> GetShablonsFromArray()
    {
        return new ObservableCollection<ShablonArchive>
        {
            new ShablonArchive { ActionName = "Закрыть окно на кухне",          SelectedAt = DateTime.Now },
            new ShablonArchive { ActionName = "Закрыть краны",                  SelectedAt = DateTime.Now },
            new ShablonArchive { ActionName = "Проверить дверцу холодильника",  SelectedAt = DateTime.Now }
        };
    }

    private static ObservableCollection<ShablonArchive> GetShablons()
    {
        return AppConfig.UseDatabase ? GetShablonsFromDb() : GetShablonsFromArray();
    }

    private static ObservableCollection<ShablonArchive> GetShablonsFromDb()
    {
        ObservableCollection<ShablonArchive> test = GetShablonsFromArray();
        test.Add(new ShablonArchive { ActionName = "Выключить свет", SelectedAt = DateTime.Now });
        return test;
    }
    private static ObservableCollection<ShablonArchive> CreateShablons()
    {
        var result = new ObservableCollection<ShablonArchive>();
        var source = new Dictionary<string, DateTime>
        {
            { "Закрыть окно на кухне",         DateTime.Now },
            { "Закрыть краны",                 DateTime.Now },
            { "Выключить свет",                DateTime.Now },
            { "Выключить газ",                 DateTime.Now },
            { "Перекрыть воду",                DateTime.Now },
            { "Проверить дверцу холодильника", DateTime.Now },
            { "Проверить дверь",               DateTime.Now },
        };

        foreach (var kv in source)
        {
            result.Add(new ShablonArchive
            {
                ActionName = kv.Key,
                SelectedAt = kv.Value
            });
        }
        return result;
    }

    public ICommand AddCommand { get; }

    public ShablonPageModel()
    {
        AddCommand = new Command(async () => await Shell.Current.GoToAsync("add"));
    }
}
