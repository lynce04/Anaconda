using Microsoft.Extensions.Logging;
using Conda_AI.View;
using Conda_AI.ViewModel;
using Conda_AI.Database;
using Conda_AI.Database.Repositories;

namespace Conda_AI
{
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
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<MainViewModel>();

            builder.Services.AddSingleton<MainPage>();

            // Database 
            builder.Services.AddSingleton<DatabaseConnection>();
            builder.Services.AddSingleton<TasksRepository>();

            return builder.Build();
        }
    }
}
