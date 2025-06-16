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
    public class TaskViewModel
    {
        public TaskModel CurrentTaskModel { get; }
        public string Name;
        public string Description;
        public DateTime DueDate;
        public TaskStatusConda Status;
        public TaskPriority Priority;
        public string Location;
        public int EstimatedEfford;
        public TaskCategory Category;
        
        public TaskViewModel(TaskModel taskModel)
        {
            CurrentTaskModel = taskModel;
            Name = taskModel.Name;
            DueDate = taskModel.DueDate;
            Status = taskModel.Status;
            Priority = taskModel.Priority;
            Location = taskModel.Location;
            EstimatedEfford = taskModel.EstimatedEffort;
            Category = taskModel.Category ?? new TaskCategory(); // Ensure Category is not null
        }
    }
}
