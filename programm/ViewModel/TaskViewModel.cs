using CommunityToolkit.Mvvm.ComponentModel;
using Conda_AI.Model;
using Conda_AI.Model.Enums;
using Conda_AI.View;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Conda_AI.ViewModel
{
    public partial class TaskViewModel : BaseViewModel
    {
        public TaskModel CurrentTaskModel { get; }
        
        public TaskViewModel(TaskModel taskModel)
        {
            CurrentTaskModel = taskModel;
        }

        public string Name
        {
            get => CurrentTaskModel.Name;
            set
            {
                if (CurrentTaskModel.Name != value)
                {
                    CurrentTaskModel.Name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string Description
        {
            get => CurrentTaskModel.Description;
            set
            {
                if (CurrentTaskModel.Description != value)
                {
                    CurrentTaskModel.Description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }
      
        public TaskStatusConda Status
        {
            get => CurrentTaskModel.Status;
            set
            {
                if (CurrentTaskModel.Status != value)
                {
                    CurrentTaskModel.Status = value;
                    OnPropertyChanged(nameof(Status));
                }
            }
        }

        public TaskPriority Priority
        {
            get => CurrentTaskModel.Priority;
            set
            {
                if (CurrentTaskModel.Priority != value)
                {
                    CurrentTaskModel.Priority = value;
                    OnPropertyChanged(nameof(Priority));
                }
            }
        }

        public DateTime DueDate
        {
            get => CurrentTaskModel.DueDate;
            set
            {
                if (CurrentTaskModel.DueDate != value)
                {
                    CurrentTaskModel.DueDate = value;
                    OnPropertyChanged(nameof(DueDate));
                }
            }
        }

        public string Location
        {
            get => CurrentTaskModel.Location;
            set
            {
                if (CurrentTaskModel.Location != value)
                {
                    CurrentTaskModel.Location = value;
                    OnPropertyChanged(nameof(Location));
                }
            }
        }

        public int EstimatedEffort
        {
            get => CurrentTaskModel.EstimatedEffort;
            set
            {
                if (CurrentTaskModel.EstimatedEffort != value)
                {
                    CurrentTaskModel.EstimatedEffort = value;
                    OnPropertyChanged(nameof(EstimatedEffort));
                }
            }
        }

        public ICommand OpenTaskCommand => new Command<TaskModel>(async (task) =>
        {
            var viewModel = new TaskViewModel(task); // ViewModel erzeugen

            await Shell.Current.GoToAsync(nameof(TaskModelPage), true,
                new Dictionary<string, object>
                {
                    { "TaskViewModel", viewModel }
                });
        });
    }
}
