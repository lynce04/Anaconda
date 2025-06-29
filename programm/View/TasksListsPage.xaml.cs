namespace Conda_AI.View;

public partial class TasksListsPage : ContentPage
{
	public TasksListsPage(ViewModel.TaskListViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}