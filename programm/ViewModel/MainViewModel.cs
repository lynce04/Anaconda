using Conda_AI.Service;

namespace Conda_AI.ViewModel;

public class MainViewModel : BaseViewModel
{
    private readonly UserService _userService;
    public CalendarViewModel CalendarVM;
    public ChatViewModel ChatVM;
    public SettingsViewModel SettingsVM;
    public TaskListViewModel TaskListVM;

    public MainViewModel(UserService userService)
    {
        Title = "Conda Assistant";
        CalendarVM = new CalendarViewModel();
        _userService = userService;
        SetWelcomeTitle();
    }

    public string WelcomeTitle { get; set; }

    public List<string> Todos { get; set; } =
    [
        "Buy groceries",
        "Walk the dog",
        "Finish homework",
        "Call mom"
    ];

    public async void SetWelcomeTitle()
    {
        WelcomeTitle = $"Hallo, {(await _userService.GetUserAsync()).Name}";
    }


    public async Task InitializeAsync()
    {
    }
}