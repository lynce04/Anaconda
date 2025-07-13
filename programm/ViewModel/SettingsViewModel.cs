// SettingsViewModel.cs
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Application = Microsoft.Maui.Controls.Application;
using Conda_AI.Resources;

namespace Conda_AI.ViewModel
{
    public class SettingsViewModel : BindableObject
    {
        private string selectedLanguage;
        private bool notificationsEnabled;
        private bool isDarkMode;

        // The AI model name is fixed for the app
        public string ModelName => "llama3";

        //available languages 
        public ObservableCollection<string> Languages { get; } = new()
        {
            "Deutsch", "Englisch"
        };

        //binding of the selected language
        public string SelectedLanguage
        {
            get => selectedLanguage;
            set
            {
                if (selectedLanguage != value)
                {
                    selectedLanguage = value;
                    Preferences.Set("Language", value);

                    // Switch language dynamically
                    var culture = value == "Deutsch" ? new CultureInfo("en") : new CultureInfo("de");
                    LocalizationResourceManager.Instance.SetCulture(culture);

                    OnPropertyChanged();
                }
            }
        }

        //binding of the notification toggle although...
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


        //binding of the Dark mode toggle
        public bool IsDarkMode
        {
            get => isDarkMode;
            set
            {
                if (isDarkMode != value)
                {
                    isDarkMode = value;
                    Preferences.Set("IsDarkMode", value);
                    // Apply theme change immediately
                    App.Current.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
                    OnPropertyChanged();
                }
            }
        }



        //this how all the properties are cleared
        public ICommand ClearCacheCommand => new Command(() =>
        {
            Preferences.Clear();
            Application.Current.MainPage.DisplayAlert("Info", "Cache geleert", "OK");
        });

      // command that resets props to default
        public ICommand ResetAppCommand => new Command(() =>
        {
            Preferences.Clear();
            SelectedLanguage = "Deutsch";
            NotificationsEnabled = false;
            IsDarkMode = false;
            Application.Current.MainPage.DisplayAlert("Info", "App zurückgesetzt", "OK");
        });

       //preferences storage by initialisation
        public SettingsViewModel()
        {
            SelectedLanguage = Preferences.Get("Language", "Deutsch");

            // Ensure culture is set at startup
            var culture = SelectedLanguage == "Deutsch" ? new CultureInfo("de") : new CultureInfo("en");
            LocalizationResourceManager.Instance.SetCulture(culture);

            NotificationsEnabled = Preferences.Get("Notifications", true);
            IsDarkMode = Preferences.Get("IsDarkMode", false);
            App.Current.UserAppTheme = IsDarkMode ? AppTheme.Dark : AppTheme.Light;
        }
    }
}

