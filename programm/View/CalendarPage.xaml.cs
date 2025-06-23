using Conda_AI.ViewModel;
using Conda_AI.Model;
using Syncfusion.Maui.Scheduler;
using Conda_AI.Converters;

namespace Conda_AI.View;

public partial class CalendarPage : ContentPage
{
	public CalendarPage(CalendarViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

    private async void OnSchedulerTapped(object sender, SchedulerTappedEventArgs e)
    {
        // Prüfen, ob ein Termin (Appointment) getroffen wurde
        if (e.Element == SchedulerElement.Appointment && e.Appointments[0] is SchedulerAppointment appointment)
        {
            AppointmentTaskConverter converter = new AppointmentTaskConverter();
            TaskModel task = converter.Convert(appointment, typeof(SchedulerAppointment), null, null);


            await Shell.Current.GoToAsync(nameof(TaskModelPage), true, new Dictionary<string, object>
            {
                { "TaskModel", task }
            });
            }
        }
    }
}