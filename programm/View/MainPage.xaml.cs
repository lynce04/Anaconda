using Conda_AI.Database.Repositories;
using Conda_AI.ViewModel;
using System.Text.Json;

namespace Conda_AI.View;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        this._tasksRepository = tasksRepository;
    }
}
