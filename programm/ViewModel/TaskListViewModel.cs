using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Conda_AI.Model;
using Conda_AI.Service;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Conda_AI.Model.Enums;

namespace Conda_AI.ViewModel
{
    public partial class TaskListViewModel : ObservableObject
    {
        private readonly TaskService _taskService;
        private readonly DatabaseService _databaseService;
        
        private List<TaskModel> taskModels = new List<TaskModel>();
        public ObservableCollection<TaskModel> Tasks { get; } = [];
        public ObservableCollection<TaskCategory> Category { get; } = [];           // A list of TaskCategory will be handed in by the database
        public ObservableCollection<string> Attribute { get; } = ["Name", "Priority", "Status", "DueDate", "Effort"];
       
        
        [ObservableProperty] private TaskCategory _selectedCategory;
        [ObservableProperty] private string _selectedAttribute;      //maybe change Type into TaskModel?
        [ObservableProperty] private ObservableCollection<TaskModel> _filteredTasks = new();
        [ObservableProperty] private bool _isRefreshing;      
        
        public ICommand IsDone { get; }


        public TaskListViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            _taskService = new TaskService(); // Assuming TaskService is accessible and instantiable  

            // Kategorien laden (asynchron)  
            _ = InitializeAsync();

            // Beispielaufgabe (kann später entfernt werden)  
            Tasks.Add(new TaskModel
            {
                Name = "Test Task",
                Description = "This is a test task",
                DueDate = DateTime.Now.AddDays(2).Date,
                Status = TaskStatusConda.ToDo,
                Priority = Model.Enums.TaskPriority.Mittel,
                Location = "zuhause",
                EstimatedEffort = 3,
                Category = null
            });
            Tasks.Add(new TaskModel
            {
                Name = "Einkaufen",
                Description = "Milch, Brot und Eier besorgen",
                DueDate = DateTime.Now.AddDays(1).Date,
                Status = TaskStatusConda.ToDo,
                Priority = Model.Enums.TaskPriority.Hoch,
                Location = "Supermarkt",
                EstimatedEffort = 1,
                Category = null,         //noch keine Kategorien verfügbar
            });

            Tasks.CollectionChanged += (s, e) => UpdateFilteredTasks();

        }


        public async Task InitializeAsync()
        {
            await LoadCategoryAsync();
            await LoadTasksAsync();

            _selectedCategory = Category.FirstOrDefault(c => c.Name == "Alle");
            _selectedAttribute = Attribute.FirstOrDefault() ?? "Name";
            UpdateFilteredTasks();
        }


        partial void OnSelectedCategoryChanged(TaskCategory value)        //fehler bei OnSelectedCategoryChanged
        {
            UpdateFilteredTasks();
        }

        partial void OnSelectedAttributeChanged(string value)
        {
            UpdateFilteredTasks();
        }

        private void UpdateFilteredTasks()
        {
            var filtered = Tasks.Where(t =>
                SelectedCategory == null ||
                SelectedCategory.Name == "Alle" ||
                (t.Category != null && t.Category.Name == SelectedCategory.Name) || t.Status != TaskStatusConda.Done  //Reminder, passt so?
            );

            // Optional: Sortierung nach Attribut
            if (!string.IsNullOrEmpty(SelectedAttribute))
            {
                filtered = SelectedAttribute switch
                {
                    "Name" => filtered.OrderBy(t => t.Name),
                    "Priority" => filtered.OrderBy(t => t.Priority),
                    "Status" => filtered.OrderBy(t => t.Status),
                    "DueDate" => filtered.OrderBy(t => t.DueDate),
                    "Effort" => filtered.OrderBy(t => t.EstimatedEffort),
                    _ => filtered
                };
            }

            FilteredTasks = new ObservableCollection<TaskModel>(filtered);
        }


        [RelayCommand]
        private async Task RefreshTasksAsync()
        {
            //Logic for refreshing a task
            IsRefreshing = true;    
            try
            {
                await LoadTasksAsync();
                await LoadCategoryAsync();
                UpdateFilteredTasks();
            }
            finally
            {
                IsRefreshing = false;
            }
        }

        private async Task LoadTasksAsync()
        {
            var allTasks = await _databaseService.Tasks.GetAllAsync();
            taskModels = allTasks ?? new List<TaskModel>();  // ?? -> wenn allTasks null ist, dann leere Liste verwenden
            UpdateTasksFromModel();
        }
        private void UpdateTasksFromModel()
        {
            Tasks.Clear();
            foreach (var task in taskModels)
            {
                Tasks.Add(task);
            }
        }

        private async Task LoadCategoryAsync()
        {
            var categories = await _databaseService.Categories.GetAllAsync();
            Category.Clear();

            if (!categories.Any(c => c.Name == "Alle"))
                Category.Add(new TaskCategory { Name = "Alle", ColorCode = "#FFFFF" });
            
            foreach (var cat in categories)
                Category.Add(cat);
        }
        private async Task LoadTasksByDateAsync()
        {

        }
    }
}
