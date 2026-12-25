using ShablonMaui.Config;
using ShablonMaui.Models;
namespace ShablonMaui.Pages;


public partial class ActionDateModalPage : ContentPage
{
    // Событие с nullable-делегатом — не будет CS8618
    public event Action<string, DateTime>? OnConfirmed;
    private int ActionId { get; set; } = 0; // Новый шаблон
    private string ActionNameText { get; set; } = string.Empty;



    public ActionDateModalPage(ShablonActionItem item)
    {
        InitializeComponent();
        // Работает и в .NET 8/9 (DateTime), и в .NET 10 (DateTime?)
        ActionDatePicker.Date = DateTime.Today;
        ActionId = item.Id;
        // ActionEntry.Text = item.ActionName ?? "Новое действие";

        ActionEntry.Text = item.Id == 0
        ? string.Empty
        : item.ActionName ?? string.Empty;
        //ActionName = item.Id == 0   ? "Новое действие": item.ActionName ?? string.Empty;

    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
    private async void OnConfirmClicked(object sender, EventArgs e)
    {
        var action = ActionEntry.Text ?? string.Empty;

        // Универсально для обеих версий: GetValueOrDefault есть у DateTime?
        // Для non-nullable DateTime тоже скомпилируется через extension
        DateTime date = ActionDatePicker.Date is null
            ? DateTime.Today
            : ActionDatePicker.Date.Value;

        if (ActionId == 0)
        {
            if (string.IsNullOrWhiteSpace(action))
            {
                await DisplayAlertAsync("Ошибка", "Введите действие", "OK");
                return;
            }
            if (!string.IsNullOrWhiteSpace(action) &&
                    !AppConfig.TestShablonActionItem.Any(x => x.ActionName == action))
            // Минимальный свободный номер(начиная с 1)
            {
                int freeId = 1;
                while (AppConfig.TestShablons.Any(x => x.Age == freeId))
                    freeId++;
                // Добавляю в статический массив
                AppConfig.TestShablonActionItem.Add(new ShablonActionItem { ActionName = action, Id = freeId });
            }
            else
                await Shell.Current.DisplayAlertAsync("Ошибка", "Задайте другое действие", "Закрыть");
        }
        else
        {
            int idToFind = ActionId;
            var existing = AppConfig.TestShablonActionItem.FirstOrDefault(x => x.Id == idToFind);

            if (existing != null)
            {
                int idx = AppConfig.TestShablonActionItem.IndexOf(existing);
                if (idx >= 0)
                {
                    AppConfig.TestShablonActionItem[idx] = new ShablonActionItem
                    {
                        ActionName = action,
                        Id = idToFind   // или новый 
                    };
                }
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Ошибка", ActionId.ToString(), "Закрыть");
                // UPDATE
                // await _repo.UpdateAsync(Current);
            }

        }

        //await Shell.Current.DisplayAlertAsync("Отладка", "Редактирование", "Закрыть");
        OnConfirmed?.Invoke(action, date);
        await Navigation.PopModalAsync();
    }
}