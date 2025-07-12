using Conda_AI.Database.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Tests.DatabaseTests.RepositoryTests
{
    public class RemindersRepositoryTest
    {
        private readonly RemindersRepository _remindersRepository;
        private readonly TasksRepository _taskRepository;
        private readonly CategoriesRepository _categoriesRepository;

        public RemindersRepositoryTest()
        {
            this._categoriesRepository = new CategoriesRepository(TestsUtils.GetDatabaseConnection());
            this._taskRepository = new TasksRepository(TestsUtils.GetDatabaseConnection(), this._categoriesRepository);
            this._remindersRepository = new RemindersRepository(TestsUtils.GetDatabaseConnection(), this._taskRepository);
        }

        [Fact]
        public async Task AssertRemindersListIsFetchedByTaskId()
        {
            var taskIndex = this._taskRepository.CreateAsync(new Conda_AI.Model.TaskModel
            {
                Name = "Test Task",
            });
            for (int i = 0; i < 3; i++)
            {
                await this._remindersRepository.CreateAsync(new Conda_AI.Model.Reminder
                {
                    TaskModel_Id = taskIndex.Id,
                    Message = $"Reminder {i + 1}",
                    Time = DateTime.Now.AddDays(i + 1)
                });
            }

            var reminders = await this._remindersRepository.GetByTaskModelIdAsync(taskIndex.Id);
            Assert.Equal(3, reminders.Count);
        }

        [Fact]
        public async Task AssertReminderIsFetchedByIdWithTask()
        {
            TestsUtils.CleanUpDatabase();
            var taskIndex = await this._taskRepository.CreateAsync(new Conda_AI.Model.TaskModel
            {
                Name = "Test Task for Reminder"
            });
            var reminderIndex = await this._remindersRepository.CreateAsync(new Conda_AI.Model.Reminder
            {
                TaskModel_Id = taskIndex,
                Message = "Test Reminder",
                Time = DateTime.Now.AddDays(1)
            });
            var fetchedReminder = await this._remindersRepository.GetReminderByIdWithTask(reminderIndex);
            Assert.Equal("Test Task for Reminder", fetchedReminder?.TaskModel?.Name);
        }
    }
}
