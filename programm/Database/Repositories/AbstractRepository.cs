using Conda_AI.Model;
using SQLite;

namespace Conda_AI.Database.Repositories
{
    /// <summary>
    /// Provides a base class for repository implementations that interact with a SQLite database.
    /// </summary>
    /// <remarks>This class is intended to be inherited by specific repository implementations. It provides
    /// common functionality for initializing the database table associated with the entity type <typeparamref
    /// name="T"/>.</remarks>
    /// <typeparam name="T">The type of the entity managed by the repository. Must be a reference type with a parameterless constructor.</typeparam>
    public class AbstractRepository<T> where T : IIdentifiableModel, new()
    {
        protected readonly SQLiteAsyncConnection Connection;

        public AbstractRepository(DatabaseConnection databaseConnection)
        {
            Connection = databaseConnection.Database;
        }

        // All methods that will do operations to the database must first call this method
        protected async Task InitAsync()
        {
            await Connection.CreateTableAsync<T>();
        }

        public async Task<List<T>> FindAllAsync()
        {
            await InitAsync();
            return await Connection.Table<T>().ToListAsync();
        }

        public async Task<T> FindAsync(int id)
        {
            await InitAsync();
            return await Connection.Table<T>()
                .Where(x => x.GetIdentifier() == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> InsertAsync(T entity)
        {
            await InitAsync();
            return await Connection.InsertAsync(entity);
        }

        public async Task<int> UpdateAsync(T entity)
        {
            await InitAsync();
            return await Connection.UpdateAsync(entity);
        }

        public async Task<int> DeleteAsync(T entity)
        {
            await InitAsync();
            return await Connection.DeleteAsync(entity);
        }

        public async Task<int> DeleteAsync(int id)
        {
            await InitAsync();
            var entity = await FindAsync(id);
            if (entity == null)
                return 0;
            return await Connection.DeleteAsync(entity);
        }
    }
}
