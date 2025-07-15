using System;
using System.IO;
using System.Threading.Tasks;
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

        // Der Pfad zur Datei, die gelöscht werden soll
        private const string NameFilePath = @"C:\Users\User\AppData\Local\Tests\Tests\Data\CondaAIUser.json";

        // Binding für den Benutzernamen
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

        // Binding für Benachrichtigungen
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

        // Binding für den Dark-Mode-Schalter
        public bool IsDarkMode
        {
            get => isDarkMode;
            set
            {
                if (isDarkMode != value)
                {
                    isDarkMode = value;
                    Preferences.Set("IsDarkMode", value);

                    // Das Design sofort anwenden
                    App.Current.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
                    OnPropertyChanged();
                }
            }
        }

        // Befehl zum Löschen des Caches
        public ICommand ClearCacheCommand => new Command(() =>
        {
            Preferences.Clear();
            Application.Current.MainPage.DisplayAlert("Info", "Cache wurde geleert", "OK");
        });

        // Befehl zum Zurücksetzen der App-Einstellungen
        public ICommand ResetAppCommand => new Command(() =>
        {
            Preferences.Clear();
            NotificationsEnabled = true;
            IsDarkMode = false;
            Application.Current.MainPage.DisplayAlert("Info", "App wurde zurückgesetzt", "OK");
        });

        // Befehl, um den Namen des Benutzers zu ändern
        public ICommand ChangeNameCommand => new Command(async () => await ChangeNameAsync());

      /* private async Task ChangeNameAsync()
        {
            // Frage den Benutzer, ob er seinen Namen ändern möchte
            var result = await Application.Current.MainPage.DisplayAlert(
                "Name ändern",
                "Möchtest du deinen aktuellen Namen löschen und ihn neu initialisieren?",
                "Ja",
                "Nein");

            if (result)
            {
                try
                {
                    // Überprüfen, ob die Datei existiert
                    if (File.Exists(NameFilePath))
                    {
                        // Lösche die Datei
                        File.Delete(NameFilePath);
                        // Zeige eine Bestätigungsmeldung an
                        await Application.Current.MainPage.DisplayAlert(
                            "Name neu initialisiert",
                            "Dein Name wird beim nächsten Start der App neu initialisiert.",
                            "OK");

                        // Setze den Benutzernamen im Preferences zurück, falls gewünscht
                        UserName = string.Empty; // Dies setzt den Namen in der App zurück.
                    }
                    else
                    {
                        await Application.Current.MainPage.DisplayAlert(
                            "Fehler",
                            "Keine Namensdatei zum Löschen gefunden.",
                            "OK");
                    }
                }
                catch (Exception ex)
                {
                    // Fehlerbehandlung, falls beim Löschen ein Fehler auftritt
                    await Application.Current.MainPage.DisplayAlert(
                        "Fehler",
                        $"Ein Fehler ist aufgetreten: {ex.Message}",
                        "OK");
                }
            }
        }

        // Initialisierung der Einstellungen
        public SettingsViewModel()
        {
            NotificationsEnabled = Preferences.Get("Notifications", true);
            IsDarkMode = Preferences.Get("IsDarkMode", false);
            UserName = Preferences.Get("UserName", string.Empty);

            // Design aus den Benutzereinstellungen übernehmen
            App.Current.UserAppTheme = IsDarkMode ? AppTheme.Dark : AppTheme.Light;
        }
    }
}
