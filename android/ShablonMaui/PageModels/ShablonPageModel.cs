using ShablonMaui.Models;
using System.Collections.ObjectModel;

namespace ShablinMaui.Model;

public class ShablonPageModel
{
    public ObservableCollection<ShablonItem> Templates { get; } = new()
    {
        new ShablonItem
        {
            Name = "Пожарная безопасность",
            AccentColor = Colors.OrangeRed,
            Items = new List<ShablonColumn>
            {
                new() { DisplayDate = "Проверить огнетушители", IsSelected= true },
                new() { DisplayDate = "Проверить выходы", IsSelected= true  },
                new() { DisplayDate = "Проверить сигнализацию", IsSelected= true  }
            }
        },
        new ShablonItem
        {
            Name = "Охрана труда",
            AccentColor = Colors.SteelBlue,
            Items = new List<ShablonColumn>
            {
                new() { DisplayDate = "Проверить СИЗ", IsSelected= true  },
                new() { DisplayDate = "Проверить инструктаж", IsSelected= true }
            }
        },
        new ShablonItem
        {
            Name = "Электробезопасность",
            AccentColor = Colors.SeaGreen,
            Items = new List<ShablonColumn>
            {
                new() { DisplayDate = "Проверить щиты", IsSelected= true  },
                new() { DisplayDate = "Проверить заземление", IsSelected= true  }
            }
        }
    };
}
