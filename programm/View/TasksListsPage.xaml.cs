namespace Conda_AI.View;

using CommunityToolkit.Maui.Markup;
using Conda_AI.ViewModel;

public partial class TasksListsPage : ContentPage
{
	public TasksListsPage(TaskListViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
    }
}

