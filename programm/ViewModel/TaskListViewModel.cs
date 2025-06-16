using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Conda_AI.Model;
using Conda_AI.Service;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace Conda_AI.ViewModel
{
    public partial class TaskListViewModel : ObservableObject
    {
        private TaskService _taskService;
        private readonly CategoryService _categoryService;

        
        
        public ObservableCollection<TaskViewModel> Tasks { get; } = new();
        public ObservableCollection<TaskCategory> Category { get; } = new();           // A list of TaskCategory will be handed in by the database
        public ObservableCollection<string> Attribute { get; } = new()
        {
            "Name", "Priority", "Status", "DueDate"
        };
       
        
        [ObservableProperty] private TaskCategory selectedCategory;
        [ObservableProperty] private string selectedAttribute;      //maybe change Type into TaskModel?
        [ObservableProperty] private ObservableCollection<TaskViewModel> filteredTasks = new();
        [ObservableProperty] private bool isRefreshing;      
        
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

            Tasks.Add(new TaskViewModel
            {
                name = "Test Task",
                description = "This is a test task",
                dueDate = DateTime.Now.AddDays(2).Date,
                status = TaskStatus.Created,
                priority = Model.Enums.TaskPriority.Mittel,
                location = "zuhause",
                estimatedEfford = 3,
                reminders = new List<Reminder>(),
                category = null,
            });
            Tasks.Add(new TaskViewModel
            {
                name = "Einkaufen",
                description = "Milch, Brot und Eier besorgen",
                dueDate = DateTime.Now.AddDays(1).Date,
                status = TaskStatus.Created,
                priority = Model.Enums.TaskPriority.Hoch,
                location = "Supermarkt",
                estimatedEfford = 1,
                reminders = new List<Reminder>(),
                category = null,         
            });

            // Fix for CS0029 and CS8601
            selectedCategory = Category.FirstOrDefault();         
            selectedAttribute = Attribute.FirstOrDefault();
            UpdateFilteredTasks();
            Tasks.CollectionChanged += (s, e) => UpdateFilteredTasks();

        }


        public async Task InitializeAsync()
        {
            await LoadCategoryAsync();
            await RefreshTasksAsync();

            selectedCategory = Category.FirstOrDefault();
            selectedAttribute = Attribute.FirstOrDefault();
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
                    "Name" => filtered.OrderBy(t => t.name),
                    "Priority" => filtered.OrderBy(t => t.priority),
                    "Status" => filtered.OrderBy(t => t.status),
                    "DueDate" => filtered.OrderBy(t => t.dueDate),
                    _ => filtered
                };
            }

            FilteredTasks = new ObservableCollection<TaskViewModel>(filtered);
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
