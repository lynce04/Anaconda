using Conda_AI.Service;

namespace Conda_AI.ViewModel;

public class MainViewModel : BaseViewModel
{
    public CalendarViewModel CalendarVM;
    public ChatViewModel ChatVM;
    public SettingsViewModel SettingsVM;
    public TaskListViewModel TaskListVM;

    private string _username;
    public string Username
    {
        get => _username;
        set
        {
            _username = value;
            OnPropertyChanged(nameof(WelcomeTitle));
        }
    }

    public MainViewModel(UserService userService, CalendarViewModel calendarVM)
    {
        Title = "Conda Assistant";
        WelcomeTitle = $"Hallo {Username ?? userService.GetUser()?.Name}";
        CalendarVM = calendarVM;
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