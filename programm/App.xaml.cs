namespace Conda_AI
{
    public partial class App : Application
    {
        public App()
        {
            var syncFusionKey = DotNetEnv.Env.GetString("SYNC_FUSION_KEY");
            if (syncFusionKey != null) Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(syncFusionKey);

            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}