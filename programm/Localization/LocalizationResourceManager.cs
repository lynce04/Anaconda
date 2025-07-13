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

        private LocalizationResourceManager()
        {
            _resourceManager = new ResourceManager("Conda_AI.Resources.Localization.AppResources", typeof(AppResources).Assembly); 
        }

        public string this[string key]
        {
            get => _resourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? $"[[{key}]]";
        }

        public void SetCulture(CultureInfo culture)
        {
            if (culture == null)
                throw new ArgumentNullException(nameof(culture));

            CultureInfo.CurrentUICulture = culture;

            // UI neu binden
            OnPropertyChanged(string.Empty);
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
