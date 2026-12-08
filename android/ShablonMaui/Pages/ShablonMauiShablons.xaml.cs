namespace ShablonMaui.Pages;

public partial class ShablonMauiShablons : ContentPage
{
	public ShablonMauiShablons()
	{
		InitializeComponent();
	}
    private void OnBorderTapped(object sender, TappedEventArgs e)
    {
        var newWindow = new Window(new About())
        {
            Title = "Новое окно",
            Width = 400,
            Height = 300
        };
        Application.Current?.OpenWindow(newWindow);
    }
}