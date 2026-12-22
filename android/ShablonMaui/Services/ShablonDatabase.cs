using SQLite;
//using ShablonMaui.Helpers;
using ShablonMaui.Models;

namespace ShablonMaui.Services;

public class ShablonDatabase
{
    private SQLiteAsyncConnection? _db;

    private async Task InitAsync()
    {
        if (_db is not null) return;

        _db = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);

        // Внешние ключи в SQLite по умолчанию выключены — включаем на соединении
        await _db.ExecuteAsync("PRAGMA foreign_keys = ON;");

        await _db.ExecuteAsync(@"
            CREATE TABLE IF NOT EXISTS Shablon (
                Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                Name         TEXT NOT NULL,
                TemplateDate TEXT NOT NULL
            );");

        await _db.ExecuteAsync(@"
            CREATE TABLE IF NOT EXISTS ActionItem (
                Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                Name        TEXT NOT NULL,
                Description TEXT
            );");

        await _db.ExecuteAsync(@"
            CREATE TABLE IF NOT EXISTS ShablonActionLink (
                Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                ShablonId    INTEGER NOT NULL,
                ActionItemId INTEGER NOT NULL,
                SortOrder    INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (ShablonId)    REFERENCES Shablon(Id)    ON DELETE CASCADE,
                FOREIGN KEY (ActionItemId) REFERENCES ActionItem(Id) ON DELETE CASCADE,
                UNIQUE (ShablonId, ActionItemId)
            );");

        await _db.ExecuteAsync(@"
            CREATE TABLE IF NOT EXISTS ShablonArchive (
                Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                ShablonId    INTEGER NOT NULL,
                ActionItemId INTEGER NOT NULL,
                ActionName   TEXT NOT NULL,
                TemplateDate TEXT NOT NULL,
                SelectedAt   TEXT NOT NULL,
                FOREIGN KEY (ShablonId)    REFERENCES Shablon(Id)    ON DELETE CASCADE,
                FOREIGN KEY (ActionItemId) REFERENCES ActionItem(Id) ON DELETE CASCADE
            );");
    }

    // ---------- Шаблоны ----------

    public async Task<int> AddShablonAsync(string name, DateTime templateDate)
    {
        await InitAsync();
        return await _db!.ExecuteAsync(
            "INSERT INTO Shablon (Name, TemplateDate) VALUES (?, ?);",
            name, templateDate.ToString("o"));
    }

    public async Task<List<Shablon>> GetShablonsAsync()
    {
        await InitAsync();
        return await _db!.QueryAsync<Shablon>(
            "SELECT * FROM Shablon ORDER BY Id DESC;");
    }

    public async Task<Shablon?> GetShablonAsync(int id)
    {
        await InitAsync();
        var list = await _db!.QueryAsync<Shablon>(
            "SELECT * FROM Shablon WHERE Id = ?;", id);
        return list.FirstOrDefault();
    }

    public async Task<int> UpdateShablonAsync(int id, string name, DateTime templateDate)
    {
        await InitAsync();
        return await _db!.ExecuteAsync(
            "UPDATE Shablon SET Name = ?, TemplateDate = ? WHERE Id = ?;",
            name, templateDate.ToString("o"), id);
    }

    public async Task<int> DeleteShablonAsync(int id)
    {
        await InitAsync();
        // Связанные ShablonActionLink и ShablonArchive удалятся каскадно
        return await _db!.ExecuteAsync("DELETE FROM Shablon WHERE Id = ?;", id);
    }

    // ---------- Действия ----------

    public async Task<int> AddActionAsync(string name, string? description = null)
    {
        await InitAsync();
        return await _db!.ExecuteAsync(
            "INSERT INTO ActionItem (Name, Description) VALUES (?, ?);",
            name, description);
    }

    public async Task<List<ShablonActionItem>> GetActionsAsync()
    {
        await InitAsync();
        return await _db!.QueryAsync<ShablonActionItem>(
            "SELECT * FROM ActionItem ORDER BY Name;");
    }

    // ---------- Привязка действий к шаблону ----------

    public async Task<int> LinkActionToShablonAsync(int shablonId, int actionItemId, int sortOrder)
    {
        await InitAsync();
        return await _db!.ExecuteAsync(
            "INSERT INTO ShablonActionLink (ShablonId, ActionItemId, SortOrder) VALUES (?, ?, ?);",
            shablonId, actionItemId, sortOrder);
    }

    public async Task<List<ShablonActionItem>> GetActionsForShablonAsync(int shablonId)
    {
        await InitAsync();
        return await _db!.QueryAsync<ShablonActionItem>(@"
            SELECT a.*
            FROM ActionItem a
            JOIN ShablonActionLink l ON l.ActionItemId = a.Id
            WHERE l.ShablonId = ?
            ORDER BY l.SortOrder;", shablonId);
    }

    public async Task<int> UnlinkActionAsync(int shablonId, int actionItemId)
    {
        await InitAsync();
        return await _db!.ExecuteAsync(
            "DELETE FROM ShablonActionLink WHERE ShablonId = ? AND ActionItemId = ?;",
            shablonId, actionItemId);
    }

    // ---------- Архив ----------

    public async Task<int> AddArchiveAsync(int shablonId, int actionItemId, DateTime selectedAt)
    {
        await InitAsync();
        // TemplateDate и ActionName берём прямо из БД в момент вставки
        return await _db!.ExecuteAsync(@"
            INSERT INTO ShablonArchive (ShablonId, ActionItemId, ActionName, TemplateDate, SelectedAt)
            SELECT s.Id, a.Id, a.Name, s.TemplateDate, ?
            FROM Shablon s, ActionItem a
            WHERE s.Id = ? AND a.Id = ?;",
            selectedAt.ToString("o"), shablonId, actionItemId);
    }

    public async Task<List<ShablonArchive>> GetArchiveAsync()
    {
        await InitAsync();
        return await _db!.QueryAsync<ShablonArchive>(
            "SELECT * FROM ShablonArchive ORDER BY SelectedAt DESC;");
    }

    // ============================================================
    // АРХИВ
    // ============================================================

    /// <summary>Архив по конкретному шаблону (новые сверху)</summary>
    public async Task<List<ShablonArchive>> GetArchiveByShablonAsync(int shablonId)
    {
        await InitAsync();
        return await _db!.QueryAsync<ShablonArchive>(@"
        SELECT * FROM ShablonArchive
        WHERE ShablonId = ?
        ORDER BY SelectedAt DESC;", shablonId);
    }

    /// <summary>Архив за период (включительно)</summary>
    public async Task<List<ShablonArchive>> GetArchiveByPeriodAsync(DateTime from, DateTime to)
    {
        await InitAsync();
        return await _db!.QueryAsync<ShablonArchive>(@"
        SELECT * FROM ShablonArchive
        WHERE SelectedAt BETWEEN ? AND ?
        ORDER BY SelectedAt DESC;",
            from.ToString("o"), to.ToString("o"));
    }

    /// <summary>Последняя запись архива по шаблону</summary>
    public async Task<ShablonArchive?> GetLastArchiveAsync(int shablonId)
    {
        await InitAsync();
        var list = await _db!.QueryAsync<ShablonArchive>(@"
        SELECT * FROM ShablonArchive
        WHERE ShablonId = ?
        ORDER BY SelectedAt DESC
        LIMIT 1;", shablonId);
        return list.FirstOrDefault();
    }

    /// <summary>Удалить запись архива</summary>
    public async Task<int> DeleteArchiveAsync(int archiveId)
    {
        await InitAsync();
        return await _db!.ExecuteAsync(
            "DELETE FROM ShablonArchive WHERE Id = ?;", archiveId);
    }

    // ============================================================
    // ДЕЙСТВИЯ (ActionItem)
    // ============================================================

    /// <summary>Обновить действие</summary>
    public async Task<int> UpdateActionAsync(int id, string name, string? description)
    {
        await InitAsync();
        return await _db!.ExecuteAsync(
            "UPDATE ActionItem SET Name = ?, Description = ? WHERE Id = ?;",
            name, description, id);
    }

    /// <summary>Удалить действие (каскадно удалит привязки и архивные записи!)</summary>
    public async Task<int> DeleteActionAsync(int id)
    {
        await InitAsync();
        return await _db!.ExecuteAsync("DELETE FROM ActionItem WHERE Id = ?;", id);
    }

    /// <summary>Действия, ещё НЕ привязанные к указанному шаблону</summary>
    public async Task<List<ShablonActionItem>> GetUnlinkedActionsAsync(int shablonId)
    {
        await InitAsync();
        return await _db!.QueryAsync<ShablonActionItem>(@"
        SELECT a.*
        FROM ActionItem a
        WHERE a.Id NOT IN (
            SELECT ActionItemId FROM ShablonActionLink WHERE ShablonId = ?
        )
        ORDER BY a.Name;", shablonId);
    }

    /// <summary>Поиск действий по подстроке имени</summary>
    public async Task<List<ShablonActionItem>> SearchActionsAsync(string term)
    {
        await InitAsync();
        return await _db!.QueryAsync<ShablonActionItem>(
            "SELECT * FROM ActionItem WHERE Name LIKE ? ORDER BY Name;",
            $"%{term}%");
    }

    // ============================================================
    // ПРИВЯЗКА (ShablonActionLink)
    // ============================================================

    /// <summary>Изменить порядок действия в шаблоне</summary>
    public async Task<int> UpdateLinkOrderAsync(int shablonId, int actionItemId, int sortOrder)
    {
        await InitAsync();
        return await _db!.ExecuteAsync(@"
        UPDATE ShablonActionLink
        SET SortOrder = ?
        WHERE ShablonId = ? AND ActionItemId = ?;",
            sortOrder, shablonId, actionItemId);
    }

    /// <summary>Привязать сразу несколько действий к шаблону (в одной транзакции)</summary>
    public async Task LinkActionsBatchAsync(int shablonId, IEnumerable<int> actionIds)
    {
        await InitAsync();
        await _db!.RunInTransactionAsync(conn =>
        {
            int order = 0;
            foreach (var actionId in actionIds)
            {
                conn.Execute(
                    "INSERT INTO ShablonActionLink (ShablonId, ActionItemId, SortOrder) VALUES (?, ?, ?);",
                    shablonId, actionId, order++);
            }
        });
    }

    /// <summary>Сколько шаблонов используют данное действие</summary>
    public async Task<int> CountShablonsForActionAsync(int actionItemId)
    {
        await InitAsync();
        return await _db!.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM ShablonActionLink WHERE ActionItemId = ?;",
            actionItemId);
    }

    // ============================================================
    // ШАБЛОНЫ
    // ============================================================

    /// <summary>Поиск шаблонов по имени</summary>
    public async Task<List<Shablon>> SearchShablonsAsync(string term)
    {
        await InitAsync();
        return await _db!.QueryAsync<Shablon>(
            "SELECT * FROM Shablon WHERE Name LIKE ? ORDER BY Name;",
            $"%{term}%");
    }

    /// <summary>Шаблоны с количеством действий (JOIN + GROUP BY)</summary>
    public class ShablonWithCount
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public DateTime TemplateDate { get; set; }
        public int ActionCount { get; set; }
    }

    public async Task<List<ShablonWithCount>> GetShablonsWithActionCountAsync()
    {
        await InitAsync();
        return await _db!.QueryAsync<ShablonWithCount>(@"
        SELECT s.Id, s.Name, s.TemplateDate,
               COUNT(l.Id) AS ActionCount
        FROM Shablon s
        LEFT JOIN ShablonActionLink l ON l.ShablonId = s.Id
        GROUP BY s.Id, s.Name, s.TemplateDate
        ORDER BY s.Name;");
    }
}