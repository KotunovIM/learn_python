using SQLite;
using ShablonMaui.Models;

namespace ShablonMaui.Services;

public class ShablonDatabase_old
{
    private SQLiteAsyncConnection _database;

    async Task Init()
    {
        if (_database is not null)
            return;

        _database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        await _database.CreateTableAsync<ShablonItem>();
    }

    // Запрос всех шаблонов
    public async Task<List<ShablonItem>> GetItemsAsync()
    {
        await Init();
        return await _database.Table<ShablonItem>().ToListAsync();
    }

    // Запрос одного шаблона по Id
    public async Task<ShablonItem> GetItemAsync(int id)
    {
        await Init();
        return await _database.Table<ShablonItem>().Where(i => i.Id == id).FirstOrDefaultAsync();
    }

    // Сохранение (автоматически определяет добавление или обновление)
    public async Task<int> SaveItemAsync(ShablonItem item)
    {
        await Init();
        if (item.Id != 0)
            return await _database.UpdateAsync(item); // Id существует → обновление
        else
            return await _database.InsertAsync(item); // Id равен 0 → добавление
    }

    // Удаление
    public async Task<int> DeleteItemAsync(ShablonItem item)
    {
        await Init();
        return await _database.DeleteAsync(item);
    }
}