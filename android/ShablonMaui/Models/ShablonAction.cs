using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace ShablonMaui.Models
{
    public class ShablonAction
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; } // Добавьте это свойство в качестве первичного ключа
        public string Name { get; set; } = "Новое действие";
        public string Description { get; set; } = "";
        public int SortOrder { get; set; } = 100;
        public Boolean Active { get; set; } = true;
    }
}
