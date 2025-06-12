using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Conda_AI.Model;
using Conda_AI.ViewModel;
using Plugin.Maui.Calendar.Models;
using Syncfusion.Maui.Scheduler;
using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;

public partial class CalendarViewModel : BaseViewModel
{
    public ObservableCollection<SchedulerAppointment> CalendarEntries { get; set; }
    public CalendarViewModel()
    {
        this.Title = "Kalendar";
        this.CalendarEntries = new ObservableCollection<SchedulerAppointment>() {

           new SchedulerAppointment             {
                StartTime = DateTime.Now.AddDays(1),
                EndTime = DateTime.Now.AddDays(1).AddHours(1),
                Subject = "Test Appointment",
                Location = "Test Location",
                Notes = "This is a test appointment for the calendar view model.",
            },
            new SchedulerAppointment
            {
                StartTime = DateTime.Now.AddDays(2),
                EndTime = DateTime.Now.AddDays(2).AddHours(2),
                Subject = "Another Appointment",
                Location = "Another Location",
                Notes = "This is another test appointment for the calendar view model.",
                Background= Colors.Green
            }

        };
    }
}
