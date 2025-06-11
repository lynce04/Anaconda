using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Conda_AI.Model;
using Conda_AI.ViewModel;
using Plugin.Maui.Calendar.Models;
using System.Collections.ObjectModel;

public partial class CalendarViewModel : BaseViewModel
{
    [ObservableProperty]
    DateTime selectedDate;

    [ObservableProperty]
    private ObservableCollection<TaskModel> allEvents = new();

    [ObservableProperty]
    private ObservableCollection<TaskModel> filteredEvents = new();

    public CalendarViewModel()
    {
        this.Title = "Kalendar";
        this.SelectedDate=DateTime.Today;
        AllEvents.Add(new TaskModel
        {
            Name = "Mental gehen",
            DueDate = DateTime.Today.AddDays(1)
        });
    }

    partial void OnSelectedDateChanged(DateTime value)
    {
        FilteredEvents = new ObservableCollection<TaskModel>(
            AllEvents.Where(e => e.DueDate.Date == value.Date)
        );
    }

    [RelayCommand]
    private void AddEvent()
    {
        var newEvent = new TaskModel
        {
            Name = "Neuer Termin",
            DueDate = SelectedDate.Date.AddHours(12)
        };

        AllEvents.Add(newEvent);
        OnSelectedDateChanged(SelectedDate); // Filter aktualisieren
    }
}
