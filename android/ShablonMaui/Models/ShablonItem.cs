namespace ShablonMaui.Models;
// Шаг 1.1
public class ShablonItem
{
    public string Name { get; set; } = "";
    public Color AccentColor { get; set; } = Colors.Gray;
    public List<ShablonColumn> Items { get; set; } = new();

}
