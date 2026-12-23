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
        public static ObservableCollection<ShablonArchive> TestShablon = new()
        {
            new ShablonArchive { ActionName = "Закрыть окно на кухне",          SelectedAt = DateTime.Now },
            new ShablonArchive { ActionName = "Закрыть краны",                  SelectedAt = DateTime.Now },
            new ShablonArchive { ActionName = "Проверить дверцу холодильника",  SelectedAt = DateTime.Now },
            new ShablonArchive { ActionName = "Выключить газ",                  SelectedAt = DateTime.Now }
        };
    }
}
