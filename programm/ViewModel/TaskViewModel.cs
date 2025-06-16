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
    public partial class TaskViewModel : BaseViewModel
    {
        public TaskModel CurrentTaskModel { get; }

        [ObservableProperty]
        public string name;

        [ObservableProperty]
        public DateTime dueDate;

        [ObservableProperty]
        public TaskStatusConda status;

        [ObservableProperty]
        public TaskPriority priority;

        [ObservableProperty]
        public string location;

        [ObservableProperty]
        public int estimatedEfford;

        [ObservableProperty]
        public TaskCategory category;
        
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

        public TaskModel ToTaskModel() => new TaskModel
        {
            Name = Name,
            DueDate = DueDate,
            Location = Location,
            EstimatedEffort = EstimatedEfford,
            Priority = Priority,
            Status = Status
        };
    }
}
