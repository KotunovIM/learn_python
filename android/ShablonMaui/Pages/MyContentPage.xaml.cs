using ShablonMaui.Models;
using ShablonMaui.PageModels;
using System.Collections.ObjectModel;

namespace ShablonMaui;

public partial class MyContentPage : ContentPage
{
	public MyContentPage(ShablonItem item)
	{
		InitializeComponent();
        BindingContext = new ShablonPageModel(); // ← обязательно
       
        // ShablonPageModel.LoadShablons(); // подумать как
        // Отображение данных
        NameLabel.Text = item.Name.ToString();
        AgeLabel.Text = $"{item.Age}";

    }

    private async void OnRemoveClicked(object sender, EventArgs e)
    {
        // например, переход на страницу добавления
        // await Navigation.PushAsync(new AddShablonPage());
    }
    private async void OnAddClicked(object sender, EventArgs e)
    {
        // например, переход на страницу добавления
        // await Navigation.PushAsync(new AddShablonPage());
    }
    private async void OnCloseClicked(object sender, EventArgs e)
    {
        // Закрыть модальную страницу
        await Navigation.PopModalAsync();
    }
    private async void MoreButtonClick(object sender, EventArgs e)
    { }
}