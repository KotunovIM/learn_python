using Microsoft.Maui.Graphics;

public static class ColorHelper
{
    public static Color GetColor(string key)
    {
        if (Application.Current?.Resources.TryGetValue(key, out var value) == true
            && value is Color color)
        {
            return color;
        }
        return Colors.Black; // если цвет не найден
    }
}