using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Conda_AI.Model;
using Conda_AI.ViewModel;
using Conda_AI.Model.Enums;
using Plugin.Maui.Calendar.Models;
using Syncfusion.Maui.Scheduler;
using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Input;
using Conda_AI.View;

public partial class CalendarViewModel : BaseViewModel
{
    private List<TaskModel> taskModels = new List<TaskModel>();
    public ObservableCollection<SchedulerAppointment> CalendarEntries { get; set; }
    public CalendarViewModel()
    {
        this.Title = "Kalendar";
        this.CalendarEntries = new ObservableCollection<SchedulerAppointment>();
        LoadMockAppointments();
    }
    private List<TaskModel> GetMockTasks()
    {
        return new List<TaskModel>
    {
        new TaskModel
        {
            Name = "Mathe lernen",
            DueDate = DateTime.Now.AddDays(1).AddHours(10),
            Location = "Zuhause",
            EstimatedEffort = 2  
        },
        new TaskModel
        {
            Name = "Projektbesprechung",
            DueDate = DateTime.Now.AddDays(2).AddHours(14),
            Location = "HTW Gebäude A",
            EstimatedEffort = 1
        },
        new TaskModel
        {
            Name = "Mental gehen",
            DueDate = DateTime.Now.AddDays(3).AddHours(14),
            Location = "Die Kluft",
            EstimatedEffort = 1
        }
    };
    }

    private void LoadMockAppointments()
    {
        CalendarEntries.Clear();

        var tasks = GetMockTasks();

        foreach (var task in tasks)
        {
            CalendarEntries.Add(new SchedulerAppointment
            {
                Subject = task.Name,
                StartTime = task.DueDate,
                EndTime = task.DueDate.AddHours(task.EstimatedEffort > 0 ? task.EstimatedEffort : 1),
                Location = task.Location,
                Notes = $"Task mit Priorität: {task.Priority}",
                Background = task.Priority switch
                {
                    TaskPriority.Hoch => Colors.Red,
                    TaskPriority.Mittel => Colors.Orange,
                    TaskPriority.Gering => Colors.Green,
                    _ => Colors.Gray
                },
                Id = task
            });
        }
    }

    public ICommand OpenTaskPageCommand => new Command<TaskModel>(async (task) =>
    {
        await Shell.Current.GoToAsync(nameof(TaskModelPage), true, new Dictionary<string, object>
        {
            {"TaskModel", task }
        });
    });


}
