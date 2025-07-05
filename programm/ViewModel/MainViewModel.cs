using Conda_AI.Service;

namespace Conda_AI.ViewModel;

public class MainViewModel : BaseViewModel
{
    public CalendarViewModel CalendarVM;
    public ChatViewModel ChatVM;
    public SettingsViewModel SettingsVM;
    public TaskListViewModel TaskListVM;

    public MainViewModel(UserService userService)
    {
        Title = "Conda Assistant";
        WelcomeTitle = $"Hallo ${userService.GetUser().Name}";
        CalendarVM = new CalendarViewModel();
    }

    public string WelcomeTitle { get; set; }

    public List<string> Todos { get; set; } =
    [
        "Buy groceries",
        "Walk the dog",
        "Finish homework",
        "Call mom"
    ];
    
    public async Task InitializeAsync()
    {
    }
}