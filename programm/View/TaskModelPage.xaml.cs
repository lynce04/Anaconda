using System.Threading.Tasks;
using Conda_AI.Model;
using Conda_AI.ViewModel;
//using HomeKit;

namespace Conda_AI.View;

[QueryProperty(nameof(TaskModel_Id), "taskId")]
public partial class TaskModelPage : ContentPage
{
	public int TaskModel_Id { get; set; }
    public TaskModelPage()
	{
		InitializeComponent();
	}

	//protected override void OnAppearing()
	//{
	//	base.OnAppearing();

 //       var mockTask = new TaskModel
 //       {
 //           TaskModel_Id = this.TaskModel_Id,
 //           Name = "Mock Aufgabe",
 //           Status = Model.Enums.TaskStatusConda.ToDo,
 //           Priority = Model.Enums.TaskPriority.Mittel,
 //           DueDate = DateTime.Now.AddDays(1),
 //       };

 //       BindingContext = new TaskViewModel(mockTask);
 //   }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("TaskModel", out var taskModel) && taskModel is TaskModel taskM)
        {
            this.BindingContext = new TaskViewModel(taskM);
        }
    }
}