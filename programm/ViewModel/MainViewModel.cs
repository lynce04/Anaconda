using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Conda_AI.View;

namespace Conda_AI.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        public CalendarViewModel CalendarVM;
        public TaskListViewModel TaskListVM;
        public SettingsViewModel SettingsVM;
        public ChatViewModel ChatVM;
        
        public List<string> Todos { get; set;  } =
        [
            "Buy groceries",
            "Walk the dog",
            "Finish homework",
            "Call mom",
        ];

        public MainViewModel()
        {
            this.Title = "Conda Assistant";
            this.CalendarVM = new CalendarViewModel();
        }
        

        public async Task InitializeAsync()
        {
        }
    }
}
