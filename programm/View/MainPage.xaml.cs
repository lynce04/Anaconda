using Conda_AI.ViewModel;

namespace Conda_AI.View;

public partial class MainPage
{
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    

}