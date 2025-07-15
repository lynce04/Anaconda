using System.Globalization;
using Microsoft.Maui.Storage;
using Conda_AI.Resources;

namespace Conda_AI
{
    public partial class App : Application
    {
        public App()
        {
            // Load and register SyncFusion license
            var syncFusionKey = DotNetEnv.Env.GetString("SYNC_FUSION_KEY");
            if (!string.IsNullOrEmpty(syncFusionKey))
                Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(syncFusionKey);

            // Set the saved app language (default: de)
            var lang = Preferences.Get("AppLanguage", "de");
            var culture = new CultureInfo(lang);
            LocalizationResourceManager.Instance.SetCulture(culture);

            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}