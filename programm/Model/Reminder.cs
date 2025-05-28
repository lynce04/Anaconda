using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Model
{
    [Table("Reminder")]
    public class Reminder: IIdentifiableModel
    {
        [PrimaryKey, AutoIncrement]
        public int Reminder_Id { get; set; }
        [Indexed, NotNull]
        public int TaskModel_Id { get; set; }
        [NotNull]
        public string Message { get; set; }
        [NotNull]
        public DateTime Time { get; set; }

        private TaskModel _taskModel;

        [Ignore]
        public TaskModel TaskModel
        {
            get => _taskModel;
            set
            {
                _taskModel = value;
                if (value != null)
                {
                    TaskModel_Id = value.TaskModel_Id;
                }
            }
        }

        public int GetIdentifier() => Reminder_Id;
    }
}
