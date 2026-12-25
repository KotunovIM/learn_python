using ShablonMaui.Config;
using ShablonMaui.Models;
using ShablonMaui.PageModels;
using ShablonMaui.Pages;



namespace ShablonMaui;

public partial class MyContentPage : ContentPage
{
    private int IsShablonId { get; set; } = 0; // Новый шаблон

    private ShablonActionItem actionItem { get; set; }
    public MyContentPage(ShablonItem item)
	{
		InitializeComponent();
        BindingContext = new ShablonPageModel(); // ← обязательно

        // ShablonPageModel.LoadShablons(); // подумать как
        // Отображение данных
        NameLabel.Text = item.Age == 0 ? "Новый шаблон" : item.Name.ToString();
        IsShablonId = item.Age;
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
        string name = NameLabel.Text;
        try
        {
            bool confirmed = await ConfirmSaveAsync();

            if (!confirmed)
            {    // Закрыть модальную страницу только после успешного сохранения
                await Navigation.PopModalAsync();
                return;
               // пользователь нажал «Нет» — не сохраняем
            }
            if (IsShablonId == 0) // INSERT в массив
            {   // Имя шаблона должно быть уникальным
                if (!string.IsNullOrWhiteSpace(name) &&
                    !AppConfig.TestShablons.Any(x => x.Name == name))
                {
                    // Минимальный свободный номер(начиная с 1)
                    int freeAge = 1;
                    while (AppConfig.TestShablons.Any(x => x.Age == freeAge))
                        freeAge++;
                    // Добавляю в статический массив
                    AppConfig.TestShablons.Add(new ShablonItem { Name = name, Age = freeAge });
                }
                else await Shell.Current.DisplayAlertAsync("Ошибка", "Задайте другое имя", "Закрыть");

                // IsShablonId = await _repo.InsertAsync(Current);
            }
            else
            {
                int ageToFind = IsShablonId;
                var existing = AppConfig.TestShablons.FirstOrDefault(x => x.Age == ageToFind);

                if (existing != null)
                {
                    int idx = AppConfig.TestShablons.IndexOf(existing);
                    if (idx >= 0)
                    {
                        AppConfig.TestShablons[idx] = new ShablonItem
                        {
                            Name = NameLabel.Text,
                            Age = ageToFind   // или новый Age
                        };
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Ошибка", "Задайте другое имя", "Закрыть");
                    // UPDATE
                    // await _repo.UpdateAsync(Current);
                }
            }
            // Закрыть модальную страницу только после успешного сохранения
            await Navigation.PopModalAsync();

        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    public async Task<bool> ConfirmSaveAsync()
    {
        //var page = Application.Current.Windows[0].Page;

        if (IsShablonId == 0)
        {
            return await Shell.Current.DisplayAlertAsync(
             "Добавить", "новый шаблон?", "Да", "Нет");
        }
        else
        {
            return await Shell.Current.DisplayAlertAsync(
             "Сохранить", "изменения?", "Да", "Нет");
        }
    }

   
    private void AgreeCheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {  // e.Value — новое состояние (true/false)
        bool isAgreed = e.Value;

    }
    private async void MoreButtonClick(object sender, TappedEventArgs e)
    {

        //var modal = new ActionDateModalPage(AppConfig.TestShablonActionItem[1]);
        //var modal = new ActionDateModalPage( );
        if (e.Parameter is ShablonActionItem item)
        {
            var modal = new ActionDateModalPage(item);
            modal.OnConfirmed += (action, date) =>
            {
                var ResultLabel_Text = $"{action} — {date:yyyy-MM-dd}";
            };
            await Navigation.PushModalAsync(modal);
        }
    }
    private async void MoreButtonClick1(object sender, EventArgs e)
    {
  

        //var modalPage = new ActionDateModalPage();
        //modalPage.OnConfirmed += (action, date) =>
        //{
        //    // Обработка возвращённых данных
        //    //  ResultLabel.Text = $"{action} - {date:yyyy-MM-dd}";
        //};
        // await Navigation.PushModalAsync(modalPage);
        // Например, включаем/отключаем кнопку
        // SubmitButton.IsEnabled = isAgreed;
        // await Shell.Current.DisplayAlertAsync(       "Добавить", "новое действие?", "Да", "Нет");
    }
}