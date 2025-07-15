using System;
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using Conda_AI.Resources.Localization;

namespace Conda_AI.Resources
{
    public class LocalizationResourceManager : INotifyPropertyChanged
    {
        private static LocalizationResourceManager _instance;
        private readonly ResourceManager _resourceManager;

        public static LocalizationResourceManager Instance => _instance ??= new LocalizationResourceManager();

        public event PropertyChangedEventHandler PropertyChanged;

        private CultureInfo _currentCulture;

        private LocalizationResourceManager()
        {
            _resourceManager = new ResourceManager("Conda_AI.Resources.Localization.AppResources", typeof(AppResources).Assembly);
            _currentCulture = CultureInfo.CurrentUICulture;
        }

        public string this[string key] =>
            _resourceManager.GetString(key, _currentCulture) ?? $"[[{key}]]";

        public void SetCulture(CultureInfo culture)
        {
            if (culture == null)
                throw new ArgumentNullException(nameof(culture));

            _currentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            CultureInfo.CurrentCulture = culture;

            // This is important to make AppResources work correctly
            AppResources.Culture = culture;

            // Trigger UI updates via binding
            OnPropertyChanged(string.Empty);
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
