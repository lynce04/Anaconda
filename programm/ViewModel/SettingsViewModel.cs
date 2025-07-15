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

        // Available languages (localized)
        public ObservableCollection<string> Languages { get; } = new()
        {
            "Deutsch", "Englisch"
        };

        // Binding of the selected language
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
                    var culture = value == "Deutsch" ? new CultureInfo("de") : new CultureInfo("en");
                    LocalizationResourceManager.Instance.SetCulture(culture);

                    // Refresh the UI for language changes
                 //   Application.Current.MainPage = new AppShell(); // Optional: Reload to reflect changes
                    OnPropertyChanged();
                }
            }
        }

        // Binding of the notification toggle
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

        // Binding of the Dark Mode toggle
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

        // Clear cache command
        public ICommand ClearCacheCommand => new Command(() =>
        {
            Preferences.Clear();
            Application.Current.MainPage.DisplayAlert("Info", "Cache geleert", "OK");
        });

        // Command that resets preferences to default
        public ICommand ResetAppCommand => new Command(() =>
        {
            Preferences.Clear();
            SelectedLanguage = "Deutsch"; // Reset to default language
            NotificationsEnabled = true;  // Reset to default notification setting
            IsDarkMode = false;          // Reset to light mode
            Application.Current.MainPage.DisplayAlert("Info", "App zurückgesetzt", "OK");
        });

        // Preferences initialization
        public SettingsViewModel()
        {
            string resolved = LocalizationResourceManager.Instance["ResetAppButton"];
            System.Diagnostics.Debug.WriteLine($"Resolved ResetAppButton: {resolved}");
            // Retrieve saved preferences or use defaults
            SelectedLanguage = Preferences.Get("Language", "Deutsch");
            NotificationsEnabled = Preferences.Get("Notifications", true);
            IsDarkMode = Preferences.Get("IsDarkMode", false);

            // Set culture based on selected language
            var culture = SelectedLanguage == "Deutsch" ? new CultureInfo("de") : new CultureInfo("en");
            LocalizationResourceManager.Instance.SetCulture(culture);

            // Set app theme based on user preference
            App.Current.UserAppTheme = IsDarkMode ? AppTheme.Dark : AppTheme.Light;
        }
    }
}
