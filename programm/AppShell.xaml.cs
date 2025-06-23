using Conda_AI.View;

namespace Conda_AI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(TaskModelPage), typeof(TaskModelPage));
        }
    }
}
