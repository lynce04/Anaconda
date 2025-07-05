using Conda_AI.Model.Enums;
using SQLite;

namespace Conda_AI.Model
{
    [Table(name: "Task")]
    public class TaskModel
    {
        [PrimaryKey, AutoIncrement]
        public int TaskModel_Id { get; set; }
        [NotNull]
        public string Name { get; set; }
        
        [NotNull]
        public string Description { get; set; }
        
        [NotNull]
        public TaskStatusConda Status { get; set; } = TaskStatusConda.ToDo;
        [NotNull]
        public TaskPriority Priority { get; set; } = TaskPriority.Mittel;
        public int Category_Id { get; set; }

        public DateTime DueDate { get; set; }
        public string Location { get; set; }
        public int EstimatedEffort { get; set; }
        
        // Name in lower case letters for search
        public string NormalizedName { get; set; }

        // Description in lower case letters for search
        public string NormalizedDescription { get; set; }
        
        private TaskCategory? _category;

        [Ignore]
        public TaskCategory? Category
        {
            get => _category;
            set
            {
                _category = value;
                if (value != null)
                    Category_Id = value.TaskCategory_Id;
            }
        }
    }
}
