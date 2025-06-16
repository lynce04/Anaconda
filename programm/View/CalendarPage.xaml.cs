using Conda_AI.ViewModel;
using Conda_AI.Model;
using Syncfusion.Maui.Scheduler;

namespace Conda_AI.View;

public partial class CalendarPage : ContentPage
{
	public CalendarPage(CalendarViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

    private void Scheduler_Tapped(object sender, SchedulerTappedEventArgs e)
    {
        if (e.Element == SchedulerElement.Appointment && e.Appointments?.FirstOrDefault() is SchedulerAppointment appt)
        {
            if (appt.Id is TaskModel task)
            {
                if (BindingContext is CalendarViewModel vm && vm.OpenTaskCommand.CanExecute(task))
                {
                    vm.OpenTaskCommand.Execute(task);
                }
            }
        }
    }

}