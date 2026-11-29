using CheckApps.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace CheckApps.PageModels
{
    public class ArchivePageModel
    {
        public ObservableCollection<ArchiveRow> Archives { get; } = new()
        {
            new ArchiveRow
            {
                Name = "Пожарная безопасность",
                AccentColor = Colors.OrangeRed

            }
            ,new ArchiveRow
            {
                Name = "Колокол",
                AccentColor = Colors.OrangeRed

            }

        };
    }
}