using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
namespace ShablonMaui.Models
{
    public class ShablonActionLink
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        // Внешние ключи (на уровне БД не enforced, связь держим в коде)
        public int ShablonId { get; set; }
        public int ActionItemId { get; set; }
        // Порядок действия внутри шаблона
        public int SortOrder { get; set; } = 0;
    }
}
