using ShablonMaui.Models;
namespace ShablonMaui.Pages;

public partial class ShablonMauiShablons : ContentPage
{
	public ShablonMauiShablons()
	{
		InitializeComponent();
	}
    private async void OnBorderTapped(object sender, TappedEventArgs e)
    {
        var item = e.Parameter as ShablonItem; // ваша модель данных
        if (item == null) return;
        // Открыть модальную страницу
        await Navigation.PushModalAsync(new MyContentPage(item));
        //var newWindow = new Window(new About())
        //{
        //    Title = "Новое окно",
        //    Width = 400,
        //    Height = 300
        //};
        //Application.Current?.OpenWindow(newWindow);
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        // например, переход на страницу добавления
        // await Navigation.PushAsync(new AddShablonPage());
    }

}