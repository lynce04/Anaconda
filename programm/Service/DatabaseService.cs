using Conda_AI.Database;
using Conda_AI.Database.Repositories;
using SQLite;

namespace Conda_AI.Service;

public class DatabaseService(
    CategoriesRepository categories,
    ExternalAccountsRepository externalAccounts,
    MessagesRepository messages,
    TasksRepository tasks,
    RemindersRepository reminders,
    DatabaseConnection connection
)
{
    public readonly CategoriesRepository Categories = categories;
    public readonly ExternalAccountsRepository ExternalAccounts = externalAccounts;
    public readonly MessagesRepository Messages = messages;
    public readonly TasksRepository Tasks = tasks;
    public readonly RemindersRepository Reminders = reminders;
    public readonly SQLiteAsyncConnection Connection = connection.Database;
}