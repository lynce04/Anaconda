using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        public record Action(string Title, string Icon);
        
        public CalendarViewModel CalendarVM;
        public TaskListViewModel TaskListVM;
        public SettingsViewModel SettingsVM;
        public ChatViewModel ChatVM;

        public Action[] Actions { get; set; } =
        [
            new("Neue Aufgabe", "plus"),
            new("Termine Machen", "calendar"),
            new("Einkaufsliste", "bullet_list")
        ];
        
        public List<string> Todos { get; set;  } =
        [
            "Buy groceries",
            "Walk the dog",
            "Finish homework",
            "Call mom",
            "Clean the house",
            "Prepare dinner",
            "Read a book",
            "Exercise for 30 minutes"
        ];

        public MainViewModel()
        {
            this.Title = "Conda Assistant";
        }

        public async Task InitializeAsync()
        {

        }
    }
}
