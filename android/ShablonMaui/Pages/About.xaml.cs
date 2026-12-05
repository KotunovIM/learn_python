using Microsoft.Maui.ApplicationModel;
namespace ShablonMaui.Pages;

public partial class About : ContentPage
{
	public About()
	{
        InitializeComponent();   // ← сначала это
        // Версия берётся из метаданных приложения, а не хардкодится
        VersionLabel.Text = $"Версия {AppInfo.Current.VersionString}";
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        try
        {
            await Shell.Current.GoToAsync("//MainPage");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Navigation failed: {ex.Message}");
        }
    }
}