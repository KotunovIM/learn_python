namespace ShablonMaui.Models;

public class Shablon
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime TemplateDate { get; set; }
}

public class ShablonActionItem
{
    public int Id { get; set; }
    public string ActionName { get; set; } = "";
    public string? Description { get; set; }
}

public class ShablonArchive
{
    public int Id { get; set; }
    public int ShablonId { get; set; }
    public int ActionItemId { get; set; }
    public string ActionName { get; set; } = "";
    public DateTime TemplateDate { get; set; }
    public DateTime SelectedAt { get; set; }
    public string? SelectedAtDay => SelectedAt.ToString("dd.MM.yyyy");
    public string? SelectedAtTime => SelectedAt.ToString("HH:mm:ss");
}