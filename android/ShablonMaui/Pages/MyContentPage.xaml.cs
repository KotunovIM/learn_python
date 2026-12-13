using ShablonMaui.Models;

namespace ShablonMaui;

public partial class MyContentPage : ContentPage
{
	public MyContentPage(ShablonItem item)
	{
		InitializeComponent();

        // Отображение данных
        NameLabel.Text = item.Name;
        AgeLabel.Text = $"Возраст: {item.Age}";

    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        // Закрыть модальную страницу
        await Navigation.PopModalAsync();
    }
}