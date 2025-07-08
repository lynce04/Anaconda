// SettingsViewModel.cs
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Application = Microsoft.Maui.Controls.Application;

namespace Conda_AI.ViewModel
{
    public class SettingsViewModel : BindableObject
    {
        private string selectedLanguage;
        private bool notificationsEnabled;
        private bool isDarkMode;

        // The AI model name is fixed for the app
        public string ModelName => "llama3";

      
        public ObservableCollection<string> Languages { get; } = new()
        {
            "Deutsch", "Englisch"
        };

      
        public string SelectedLanguage
        {
            get => selectedLanguage;
            set
            {
                if (selectedLanguage != value)
                {
                    selectedLanguage = value;
                    Preferences.Set("Language", value);
                    OnPropertyChanged();
                }
            }
        }

        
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




        public ICommand ClearCacheCommand => new Command(() =>
        {
            Preferences.Clear();
            Application.Current.MainPage.DisplayAlert("Info", "Cache geleert", "OK");
        });

      
        public ICommand ResetAppCommand => new Command(() =>
        {
            Preferences.Clear();
            SelectedLanguage = "Deutsch";
            NotificationsEnabled = false;
            IsDarkMode = false;
            Application.Current.MainPage.DisplayAlert("Info", "App zurückgesetzt", "OK");
        });

       
        public SettingsViewModel()
        {
            SelectedLanguage = Preferences.Get("Language", "Deutsch");
            NotificationsEnabled = Preferences.Get("Notifications", true);
            IsDarkMode = Preferences.Get("IsDarkMode", false);
            App.Current.UserAppTheme = IsDarkMode ? AppTheme.Dark : AppTheme.Light;
        }
    }
}

