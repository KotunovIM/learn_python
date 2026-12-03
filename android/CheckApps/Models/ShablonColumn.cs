namespace CheckApps.Models;
// Шаг 1.2
public class ShablonColumn
{
    public ShablonItem Item { get; set; } = new();
    public bool IsSelected { get; set; }
    public string DisplayDate => Item.CreatedDate.ToString("dd.MM.yyyy");
}
