using CommunityToolkit.Mvvm.ComponentModel;
using Conda_AI.Model;
using Conda_AI.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Conda_AI.ViewModel
{
    public partial class TaskViewModel : ObservableObject
    {
        private TaskModel _taskModel;
        [ObservableProperty] public string name;
        [ObservableProperty] public string description;
        [ObservableProperty] public DateTime dueDate;
        [ObservableProperty] public TaskStatus status;
        [ObservableProperty] public TaskPriority priority;
        [ObservableProperty] public string location;
        [ObservableProperty] public int estimatedEfford;
        [ObservableProperty] public List<Reminder> reminders;
        [ObservableProperty] public TaskCategory category;
        [ObservableProperty] private TaskCategory selectedCategory;

        public ICommand EditCommand()
        {
            return null;
        }


        public ICommand SaveCommand()
        {
            return null;
        }
    }
}
