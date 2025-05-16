using Conda_AI.Model;
using Conda_AI.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Conda_AI.ViewModel
{
    internal class TaskListViewModel
    {
        private TaskService _taskService;
        public ObservableCollection<TaskViewModel> Tasks;

        public ICommand AddTaskCommand()
        {
            return null;
        }

        public ICommand DeleteTaskCommand(int taskId)
        {
            return null;
        }

        public ICommand RefreshTasksCommand()
        {
            return null;
        }

        private async Task LoadTasksByDateAsync()
        {

        }
    }
}
