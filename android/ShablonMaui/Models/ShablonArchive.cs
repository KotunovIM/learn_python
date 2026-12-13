using SQLite;
namespace ShablonMaui.Models
{
    public class ShablonArchive_old
    {
        //  string s1 = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"); // 09.12.2026 14:35:07
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; } // Добавьте это свойство в качестве первичного ключа
        public string Name { get; set; } = "";
        public string TemplateName { get; set; } = "";
        public DateTime TimeOperation { get; set; }= DateTime.Now;
    }
}
