using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;

using ShablonMaui.Models;

namespace ShablonMaui.Config
{
    
    public static class AppConfig
    {
        public static bool UseDatabase = false;   // true — из БД, false — из массива
        public static ObservableCollection<ShablonItem> TestShablons { get; set; } = new()
        {
             new ShablonItem { Name = "+ Добавить", Age = 0 }
            //,new ShablonItem { Name = "Alice", Age = 30 }
            //,new ShablonItem { Name = "Bob",   Age = 25 }
            //,new ShablonItem { Name = "Carol", Age = 41 }
        };
        public static ObservableCollection<ShablonArchive> TestShablonArhive { get; set; } = new()
        {
            // new ShablonArchive { ActionName = "Закрыть окно на кухне",          SelectedAt = DateTime.Now }
            //,new ShablonArchive { ActionName = "Закрыть краны",                  SelectedAt = DateTime.Now }
            //,new ShablonArchive { ActionName = "Проверить дверцу холодильника",  SelectedAt = DateTime.Now }
            //,new ShablonArchive { ActionName = "Выключить газ",                  SelectedAt = DateTime.Now }
        };
        public static ObservableCollection<ShablonActionItem> TestShablonActionItem { get; set; } = new()
        {
            new ShablonActionItem { ActionName = "+ Добавить", Id = 0 }
            //,new ShablonActionItem { ActionName = "Закрыть окно на кухне", Id = 30 }
            //,new ShablonActionItem { ActionName = "Закрыть краны",   Id = 25 }
            //,new ShablonActionItem { ActionName = "Выключить свет", Id = 41 }
            //,new ShablonActionItem { ActionName = "Выключить газ", Id = 1 }
            //,new ShablonActionItem { ActionName = "Перекрыть воду", Id = 2 }
            //,new ShablonActionItem { ActionName = "Проверить дверцу холодильника", Id = 41 }
            //,new ShablonActionItem { ActionName = "Проверить дверь", Id = 41 }
        };

    }
}
