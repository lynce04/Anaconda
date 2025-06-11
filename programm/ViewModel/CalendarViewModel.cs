using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Plugin.Maui.Calendar;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Conda_AI.Service;
using Plugin.Maui.Calendar.Models;
using Conda_AI.Model;

namespace Conda_AI.ViewModel
{

    public partial class CalendarViewModel : BaseViewModel
    {
        [ObservableProperty]
        DateTime selectedDate = DateTime.Now;

        public EventCollection CalendarEntries { get; set; }



        public CalendarViewModel()
        {
            this.Title = "Kalendar";

            this.CalendarEntries = new EventCollection
            {
                [DateTime.Now] = new List<TaskModel>
                {
                    new TaskModel {
                        Name = "Meeting with team",
                        DueDate = DateTime.Now.AddHours(2),
                        Location = "Office",
                        EstimatedEffort = 60,
                        Status = Model.Enums.TaskStatusConda.ToDo,
                        Priority = Model.Enums.TaskPriority.Hoch
                    },

                    new TaskModel {
                        Name = "Doctor's appointment",
                        DueDate = DateTime.Now.AddDays(1).AddHours(10),
                        Location = "Clinic",
                        EstimatedEffort = 30,
                        Status = Model.Enums.TaskStatusConda.ToDo,
                        Priority = Model.Enums.TaskPriority.Gering
                    }
                },

                [new DateTime(2025, 6, 16)] = new List<TaskModel>
                {
                    new TaskModel {
                        Name = "Project deadline",
                        DueDate = DateTime.Today.AddDays(1).AddHours(9),
                        Location = "Home Office",
                        EstimatedEffort = 120,
                        Status = Model.Enums.TaskStatusConda.ToDo,
                        Priority = Model.Enums.TaskPriority.Mittel
                    }
                }
            };

        }

        public ICommand LoadTasksCommand()
        {
            return null;
        }
    }
}
