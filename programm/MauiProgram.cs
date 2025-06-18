using CommunityToolkit.Maui;
using Conda_AI.Database;
using Conda_AI.Database.Repositories;
using Conda_AI.Service;
using Conda_AI.View;
using Conda_AI.ViewModel;
using DotNetEnv;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;

namespace Conda_AI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            }).UseMauiCommunityToolkit();
#if DEBUG
        builder.Logging.AddDebug();
#endif

        Env.TraversePath().Load();
        builder.ConfigureSyncfusionCore();

        // Services
        builder.Services.AddSingleton<UserService>();

        // ViewModels
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<ChatViewModel>();
        builder.Services.AddSingleton<CalendarViewModel>();
        builder.Services.AddSingleton<TaskListViewModel>();
        // Views
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<ChatPage>();
        builder.Services.AddTransient<CalendarPage>();
        builder.Services.AddTransient<TasksListsPage>();
        builder.Services.AddTransient<OnBoardingPage>();
        // Database 
        builder.Services.AddSingleton<DatabaseConnection>();
        builder.Services.AddSingleton<TasksRepository>();
        builder.Services.AddSingleton<CategoriesRepository>();
        builder.Services.AddSingleton<MessagesRepository>();
        builder.Services.AddSingleton<RemindersRepository>();
        builder.Services.AddSingleton<ExternalAccountsRepository>();
        return builder.Build();
    }
}