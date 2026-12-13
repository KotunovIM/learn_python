using SQLite;

namespace ShablonMaui.Models;
// Шаг 1.1
public class ShablonItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; } // Добавьте это свойство в качестве первичного ключа

    public string Name { get; set; } = "";
    public int Age { get; set; } = 0;
    //public List<ShablonColumn> Items { get; set; } = new();

}
