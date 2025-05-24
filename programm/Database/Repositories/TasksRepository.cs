using Conda_AI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Database.Repositories
{
    public class TasksRepository : AbstractRepository<TaskModel>
    {
        public TasksRepository(DatabaseConnection databaseConnection) : base(databaseConnection)
        {}
    }
}
