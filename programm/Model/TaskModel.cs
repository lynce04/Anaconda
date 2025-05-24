using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Conda_AI.Model.Enums;
using SQLite;

namespace Conda_AI.Model
{
    [Table(name: "Task")]
    public class TaskModel: IIdentifiableModel
    {
        [PrimaryKey, AutoIncrement]
        public int TaskModel_Id { get; set; }
        [NotNull]
        public string Name { get; set; }
        [NotNull]
        public TaskStatusConda Status { get; set; } = TaskStatusConda.ToDo;
        [NotNull]
        public TaskPriority Priority { get; set; } = TaskPriority.Mittel;
        public int Category_Id { get; set; }

        public DateTime DueDate { get; set; }
        public int Location_Id { get; set; }
        public int EstimatedEffort { get; set; }

        public int GetIdentifier()
        {
            return this.TaskModel_Id;
        }
    }
}
