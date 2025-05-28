using Conda_AI.Database.Repositories;
using Conda_AI.ViewModel;
using System.Text.Json;

namespace Conda_AI.View;

public partial class MainPage : ContentPage
{
    int count = 0;
    private TasksRepository _tasksRepository;

    public MainPage(MainViewModel viewModel, TasksRepository tasksRepository)
    {
        InitializeComponent();
        BindingContext = viewModel;
        this._tasksRepository = tasksRepository;
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        await _tasksRepository.CreateAsync(new Model.TaskModel
        {
            Name = "Super Cool Task",
            DueDate = DateTime.Now.AddDays(7),
            Priority = Model.Enums.TaskPriority.Mittel
        });
    }

    private async void ShowButton_Clicked(object sender, EventArgs e)
    {
        TasksText.Text = JsonSerializer.Serialize<List<Model.TaskModel>>(
            await _tasksRepository.FindAllAsync()
        );

        SemanticScreenReader.Announce(TasksText.Text);
    }
}
