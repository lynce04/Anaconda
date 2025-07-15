using System.Windows.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Application = Microsoft.Maui.Controls.Application;

namespace Conda_AI.ViewModel
{
    public class SettingsViewModel : BindableObject
    {
        private bool notificationsEnabled;
        private bool isDarkMode;
        private string userName;
        public string UserName
        {
            get => userName;
            set
            {
                if (userName != value)
                {
                    userName = value;
                    Preferences.Set("UserName", value);
                    OnPropertyChanged();
                }
            }
        }
        // Der KI-Modellname ist fest
        public string ModelName => "llama3";

        // Binding der Benachrichtigungen
        public bool NotificationsEnabled
        {
            get => notificationsEnabled;
            set
            {
                if (notificationsEnabled != value)
                {
                    notificationsEnabled = value;
                    Preferences.Set("Notifications", value);
                    OnPropertyChanged();
                }
            }
        }

        // Binding des Dark-Mode-Toggles
        public bool IsDarkMode
        {
            get => isDarkMode;
            set
            {
                if (isDarkMode != value)
                {
                    isDarkMode = value;
                    Preferences.Set("IsDarkMode", value);

                    // Design sofort anwenden
                    App.Current.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
                    OnPropertyChanged();
                }
            }
        }

        // Befehl: Cache löschen
        public ICommand ClearCacheCommand => new Command(() =>
        {
            Preferences.Clear();
            Application.Current.MainPage.DisplayAlert("Info", "Cache geleert", "OK");
        });

        // Befehl: App zurücksetzen
        public ICommand ResetAppCommand => new Command(() =>
        {
            Preferences.Clear();
            NotificationsEnabled = true;
            IsDarkMode = false;
            Application.Current.MainPage.DisplayAlert("Info", "App zurückgesetzt", "OK");
        });

        // Initialisierung
        public SettingsViewModel()
        {
            NotificationsEnabled = Preferences.Get("Notifications", true);
            IsDarkMode = Preferences.Get("IsDarkMode", false);
            UserName = Preferences.Get("UserName", string.Empty);
            // Design aus Preferences übernehmen
            App.Current.UserAppTheme = IsDarkMode ? AppTheme.Dark : AppTheme.Light;
        }
    }
}
