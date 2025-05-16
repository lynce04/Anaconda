using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Model
{
    internal class Reminder
    {
        public int Reminder_Id { get; set; }
        public int TaskModel_Id { get; set; }
        public string Message { get; set; }
        public DateTime Time { get; set; }
    }
}
