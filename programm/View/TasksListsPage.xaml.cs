namespace Conda_AI.View;

public partial class TasksListsPage : ContentPage
{
	public TasksListsPage()
	{
		InitializeComponent();
		BindingContext = new ViewModel.TaskListViewModel();
    }
}