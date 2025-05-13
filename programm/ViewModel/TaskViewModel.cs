using Conda_Assistant.Model;
using Conda_Assistant.Model.Enums;
using Uno.Foundation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Conda_Assistant.ViewModel
{
    internal class TaskViewModel
    {
        private TaskModel _taskModel;
        public string Name;
        public string Description;
        public DateTime DueDate;
        public TaskStatus Status;
        public TaskPriority Priority;
        public Location Location;
        public int EstimatedEfford;
        public List<Reminder> Reminders;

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
