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
        private DatabaseService _databaseService;
        private readonly CategoryService _categoryService;
        
        private List<TaskModel> taskModels = new List<TaskModel>();
        public ObservableCollection<TaskModel> Tasks { get; } = [];
        //public ObservableCollection<TaskCategory> Category { get; } = [];           // A list of TaskCategory will be handed in by the database
        public ObservableCollection<string> Attribute { get; } = ["Name", "Priority", "Status", "DueDate", "Effort"];
       
        
        [ObservableProperty] 
        private TaskCategoryEnum _selectedCategory;

        [ObservableProperty] 
        private string _selectedAttribute;      //maybe change Type into TaskModel?

        [ObservableProperty] 
        private ObservableCollection<TaskModel> _filteredTasks = new();

        [ObservableProperty] 
        private bool _isRefreshing;      
        
        public ICommand IsDone { get; }
        public IRelayCommand RefreshTasksCommand { get; }
        public IRelayCommand<TaskModel> GoToTaskPageCommand { get; }
        public IRelayCommand AddTaskCommand { get; }


        public TaskListViewModel(DatabaseService databaseService, CategoryService categoryService)
        {
            _databaseService = databaseService;
            _categoryService = categoryService;

            // Kategorien laden (asynchron)  
            _ = InitializeAsync();

            // Commands
            RefreshTasksCommand = new AsyncRelayCommand(RefreshTasksAsync);
            GoToTaskPageCommand = new AsyncRelayCommand<TaskModel>(GoToTaskPageAsync);
            AddTaskCommand = new AsyncRelayCommand(AddTaskAsync);

            Tasks.CollectionChanged += (s, e) => UpdateFilteredTasks();

        }


        public async Task InitializeAsync()
        {
            await LoadCategoryAsync();
            await LoadTasksAsync();

            _selectedCategory = Category.FirstOrDefault(c => c.Name == "Alle");         //UMSCHREIBEN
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

        /// <summary>
        /// updates the FilteredTasks collection based on the selected category and attribute
        /// </summary>
        private void UpdateFilteredTasks()
        {
            var filtered = Tasks.Where(t =>
                SelectedCategory == null ||
                SelectedCategory.Name == "Alle" ||
                (t.Category != null && t.Category.Name == SelectedCategory.Name) || t.Status != TaskStatusConda.Done  //Reminder, passt so? UMSCHREIBEN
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

        /// <summary>
        /// refreshes the tasks and categories from the database
        /// </summary>
        /// <returns></returns>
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

        /// <summary>
        /// fetches all tasks from the database and updates the local taskModels list
        /// </summary>
        /// <returns></returns>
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

        /// <summary>
        /// loads all categories from the database and adds them to the Category collection
        /// </summary>
        /// <returns></returns>
        private async Task LoadCategoryAsync()
        {
            var categories = await _databaseService.Categories.GetAllAsync();
            Category.Clear();

            if (!categories.Any(c => c.Name == "Alle"))
                Category.Add(new TaskCategory { Name = "Alle", ColorCode = "#FFFFF" });
            
            foreach (var cat in categories)
                Category.Add(cat);
        }

        /// <summary>
        /// goes to the TaskModelPage for the selected task
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task GoToTaskPageAsync(TaskModel task)
        {
            if (task == null)
                return;

            await Shell.Current.GoToAsync($"taskmodelpage?taskId={task.TaskModel_Id}");
        }

        
        private async Task AddTaskAsync()
        {
            TaskModel newTask = new TaskModel()
            {
                Description = "hasi",
                Category = _categoryService.GetCategoryByName("Privat")

            };
            GoToTaskPageAsync(newTask);
        }
    }
}
