using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        public CalendarViewModel CalendarVM;
        public TaskListViewModel TaskListVM;
        public SettingsViewModel SettingsVM;
        public ChatViewModel ChatVM;

        public MainViewModel()
        {
            this.Title = "Conda Assistant";
        }

        public async Task InitializeAsync()
        {

        }
    }
}
