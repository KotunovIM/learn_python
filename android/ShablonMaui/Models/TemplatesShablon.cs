using SQLite;

namespace ShablonMaui.Models
{
    public class TemplatesShablon
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; } // Добавьте это свойство в качестве первичного ключа
        public string Name { get; set; } = "Новый шаблон";
        public int Age { get; set; } = 0;
        public Boolean Active { get; set; } = true;
        public int SortOrder { get; set; } = 100;

    }
}
