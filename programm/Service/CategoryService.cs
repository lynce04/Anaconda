using Conda_AI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Service
{
    internal class CategoryService
    {
        private readonly List<TaskCategory> temporaryDatabaseCategoryList = new List<TaskCategory>
        {
            new TaskCategory { Name = "Alle", ColorCode = "#CCCCCC" },
            new TaskCategory { Name = "Arbeit", ColorCode = "#FFAA00" },
            new TaskCategory { Name = "Privat", ColorCode = "#00AAFF" },
            new TaskCategory { Name = "Einkauf", ColorCode = "#00CC66" },
            new TaskCategory { Name = "Sonstiges", ColorCode = "#AAAAAA" }
        };

        public async  Task<List<TaskCategory>> GetAllCategories()
        {
            await Task.Delay(200);      //simulates db request
            return temporaryDatabaseCategoryList;
        }

        public TaskCategory GetCategoryByName(string name) => temporaryDatabaseCategoryList.FirstOrDefault(c => c.Name == name);
    }
}
