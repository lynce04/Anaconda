using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Conda_Assistant.Model.Enums;

namespace Conda_Assistant.Model
{
    internal class TaskModel
    {
        public string Name { get; set; }
        public TaskStatusConda Status { get; set; }
        public TaskPriority Priority { get; set; }
        public TaskCategory Category { get; set; }

        public DateTime DueDate { get; set; }
        public Location Location { get; set; }
        public int EstimatedEffort { get; set; }
        public List<Reminder> Reminders { get; set; }
    }
}
