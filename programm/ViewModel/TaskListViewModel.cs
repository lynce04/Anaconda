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
        private TaskService _taskService;
        private readonly CategoryService _categoryService;
        
        public ObservableCollection<TaskModel> Tasks { get; } = [];
        public ObservableCollection<TaskCategory> Category { get; } = [];           // A list of TaskCategory will be handed in by the database
        public ObservableCollection<string> Attribute { get; } = ["Name", "Priority", "Status", "DueDate"];
       
        
        [ObservableProperty] private TaskCategory _selectedCategory;
        [ObservableProperty] private string _selectedAttribute;      //maybe change Type into TaskModel?
        [ObservableProperty] private ObservableCollection<TaskModel> _filteredTasks = new();
        [ObservableProperty] private bool _isRefreshing;      
        
        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand RefreshTasksCommand { get; }
        public ICommand IsDone { get; }


        public TaskListViewModel()
        {
            _taskService = new TaskService();
            _categoryService = new CategoryService();

            AddTaskCommand = new RelayCommand(AddTask);
            DeleteTaskCommand = new RelayCommand<int>(DeleteTask);
            RefreshTasksCommand = new AsyncRelayCommand(RefreshTasksAsync);

            // Kategorien laden (asynchron)
            _ = InitializeAsync();

            var privateCategory = Category.FirstOrDefault(c => c.Name == "Privat");
            var einkaufenCategory = Category.FirstOrDefault(c => c.Name == "Einkauf");

            Tasks.Add(new TaskModel
            {
                Name= "Test Task",
                Description = "This is a test task",
                DueDate = DateTime.Now.AddDays(2).Date,
                Status = TaskStatusConda.ToDo,
                Priority = Model.Enums.TaskPriority.Mittel,
                Location = "zuhause",
                EstimatedEffort = 3,
                Category = null,
            });
            Tasks.Add(new TaskModel
            {
                Name = "Einkaufen",
                Description = "Milch, Brot und Eier besorgen",
                DueDate = DateTime.Now.AddDays(1).Date,
                Status = TaskStatusConda.Done,
                Priority = Model.Enums.TaskPriority.Hoch,
                Location = "Supermarkt",
                EstimatedEffort = 1,
                Category = null,         
            });

            // Fix for CS0029 and CS8601
            _selectedCategory = Category.FirstOrDefault();         
            _selectedAttribute = Attribute.FirstOrDefault();
            UpdateFilteredTasks();
            Tasks.CollectionChanged += (s, e) => UpdateFilteredTasks();

        }


        public async Task InitializeAsync()
        {
            await LoadCategoryAsync();
            await RefreshTasksAsync();

            _selectedCategory = Category.FirstOrDefault();
            _selectedAttribute = Attribute.FirstOrDefault();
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
                (t.Category != null && t.Category.Name == SelectedCategory.Name) ||
                t.Name == "Test Task" ||
                t.Name == "Einkaufen"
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
                    _ => filtered
                };
            }

            FilteredTasks = new ObservableCollection<TaskModel>(filtered);
        }

        private void AddTask()      // probably in another Class wich does the Popup when the + Button is pressed
        {
            //Logic for adding a task
        }

        private void DeleteTask(int taskId)      // probably in another Class wich does the Popup when you click on a Task
        {
            //Logic for deleting a task
        }

        private async Task RefreshTasksAsync()
        {
            //Logic for refreshing a task
        }

        private async Task LoadTasksByDateAsync()
        {

        }
        private async Task LoadCategoryAsync()
        {
            var categories = await _categoryService.GetAllCategories();
            Category.Clear();
            foreach (var cat in categories)
                Category.Add(cat);
        }
    }
}
