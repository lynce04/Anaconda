using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Markup;
using Conda_AI.View;
using Conda_AI.ViewModel;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;

namespace Conda_AI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseMauiCommunityToolkitMarkup()
                .ConfigureSyncfusionCore()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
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

            // Database 
            builder.Services.AddSingleton<Database.DatabaseConnection>();
            builder.Services.AddSingleton<Database.Repositories.TasksRepository>();
            builder.Services.AddSingleton<Database.Repositories.CategoriesRepository>();
            builder.Services.AddSingleton<Database.Repositories.MessagesRepository>();
            builder.Services.AddSingleton<Database.Repositories.RemindersRepository>();
            builder.Services.AddSingleton<Database.Repositories.ExternalAccountsRepository>();
            
            // Services
            builder.Services.AddSingleton<Service.DatabaseService>();
            
            return builder.Build();
        }
    }
}
