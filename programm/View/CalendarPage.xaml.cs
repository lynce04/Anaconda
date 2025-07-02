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
        
    }
}