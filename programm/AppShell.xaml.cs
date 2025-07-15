using Conda_AI.Database;
using Conda_AI.View;

namespace Conda_AI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("taskmodelpage", typeof(TaskModelPage));
        Routing.RegisterRoute("calendarpage", typeof(CalendarPage));
        Routing.RegisterRoute(nameof(OnBoardingPage), typeof(OnBoardingPage));
        Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
    }

    protected override void OnAppearing()
    {
        // Call SetupRouting after initialization
        _ = SetupRouting();
    }

    private static async Task SetupRouting()
    {
        if (!File.Exists(Constants.GetUserFilePath())) await Current.GoToAsync(nameof(OnBoardingPage), animate: false);
    }
}