using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Model
{
    [Table("Reminder")]
    public class Reminder
    {
        [PrimaryKey, AutoIncrement]
        public int Reminder_Id { get; set; }
        [Indexed, NotNull]
        public int TaskModel_Id { get; set; }
        [NotNull]
        public string Message { get; set; }
        [NotNull]
        public DateTime Time { get; set; }
    }
}
