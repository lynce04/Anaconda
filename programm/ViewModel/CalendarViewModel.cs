using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Conda_Assistant.Service;

namespace Conda_Assistant.ViewModel
{
    internal class CalendarViewModel : BaseViewModel
    {
        private TaskService _taskService;
        private ReminderService _reminderService;
        public DateTime SelectedDate;
        public ObservableCollection<TaskViewModel> Tasks;

        public ICommand LoadTasksCommand()
        {
            return null;
        }
    }
}
