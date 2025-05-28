using Conda_AI.Model;

namespace Conda_AI.Database.Repositories
{
    public class RemindersRepository(DatabaseConnection databaseConnection, TasksRepository tasksRepository) :
        AbstractRepository<Reminder>(databaseConnection)
    {
        private readonly TasksRepository _tasksRepository = tasksRepository;

        /// <summary>
        /// Retrieves a list of reminders associated with the specified task model ID.
        /// </summary>
        /// <remarks>This method initializes the database connection before querying for reminders. Ensure
        /// that  the task model ID provided is valid and corresponds to an existing task model.</remarks>
        /// <param name="taskModelId">The unique identifier of the task model for which reminders are to be retrieved.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of  <see
        /// cref="Reminder"/> objects associated with the specified task model ID. If no reminders  are found, the list
        /// will be empty.</returns>
        public async Task<List<Reminder>> GetByTaskModelIdAsync(int taskModelId)
        {
            await InitAsync();
            return await Connection.Table<Reminder>()
                .Where(x => x.TaskModel_Id == taskModelId)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves a reminder by its unique identifier and populates its associated task, if available.
        /// </summary>
        /// <remarks>This method asynchronously retrieves a reminder and, if the reminder has a valid
        /// associated task identifier,  fetches the corresponding task and assigns it to the <see
        /// cref="Reminder.TaskModel"/> property.</remarks>
        /// <param name="id">The unique identifier of the reminder to retrieve. Must be a positive integer.</param>
        /// <returns>A <see cref="Reminder"/> object if a reminder with the specified identifier exists; otherwise, <see
        /// langword="null"/>. If the reminder has an associated task, the <see cref="Reminder.TaskModel"/> property
        /// will be populated.</returns>
        public async Task<Reminder?> GetReminderByIdWithTask(int id)
        {
            var reminder = await this.GetByIdAsync(id);
            TaskModel? task = null;
            if (reminder != null && reminder.TaskModel_Id > 0)
            {
                task = await _tasksRepository.GetByIdAsync(reminder.TaskModel_Id);
                reminder.TaskModel = task;
            }
            return reminder;
        }
    }
}
